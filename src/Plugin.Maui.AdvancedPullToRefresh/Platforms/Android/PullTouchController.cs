// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

using Android.Animation;
using Android.Views;
using Android.Views.Animations;
using AndroidX.RecyclerView.Widget;

namespace Plugin.Maui.AdvancedPullToRefresh.Platforms.Android;

/// <summary>
/// Android: the pull on the <see cref="RecyclerView"/> of the list. When the list is at its top and the finger moves
/// down, the touches are intercepted and become the pull (with resistance): in push mode the list moves down with them,
/// in overlay the list stays still and only the indicator comes down. At the release the indicator goes away, or stays
/// at its height while refreshing.
/// </summary>
/// <remarks>
/// A listener of the touches of the list (<see cref="RecyclerView.IOnItemTouchListener"/>) instead of a nested
/// scrolling parent: it sees the gesture before the items and does not need a native container around the list. The
/// stretch effect of the list is turned off: at the top it would compete with the pull.
/// </remarks>
internal sealed class PullTouchController : Java.Lang.Object, RecyclerView.IOnItemTouchListener
{
	/// <summary>
	/// Duration of the movements of the list after the release.
	/// </summary>
	private const long SettleMilliseconds = 220;

	/// <summary>
	/// The list.
	/// </summary>
	private readonly RecyclerView list;

	/// <summary>
	/// The control.
	/// </summary>
	private readonly PullToRefreshView owner;

	/// <summary>
	/// Pixels per device independent unit.
	/// </summary>
	private readonly float density;

	/// <summary>
	/// The movement that starts a drag, in pixels.
	/// </summary>
	private readonly int touchSlop;

	/// <summary>
	/// The overscroll mode of the list before the control, restored at the end.
	/// </summary>
	private readonly OverScrollMode originalOverScrollMode;

	/// <summary>
	/// Where the finger went down, on the screen.
	/// </summary>
	private float startX;

	/// <summary>
	/// Where the pull started, on the screen.
	/// </summary>
	private float startY;

	/// <summary>
	/// Whether the touches belong to the pull.
	/// </summary>
	private bool pulling;

	/// <summary>
	/// The running movement of the list.
	/// </summary>
	private ValueAnimator? animator;

	/// <summary>
	/// The space above the list (or, in overlay, the distance of the indicator), in device independent units.
	/// </summary>
	private double gap;

	/// <summary>
	/// Initializes a new instance of the <see cref="PullTouchController"/> class and attaches it to the list.
	/// </summary>
	/// <param name="list">The list.</param>
	/// <param name="owner">The control.</param>
	public PullTouchController(RecyclerView list, PullToRefreshView owner)
	{
		this.list = list;
		this.owner = owner;
		this.density = list.Resources?.DisplayMetrics?.Density ?? 1;
		this.touchSlop = (list.Context is { } context ? ViewConfiguration.Get(context)?.ScaledTouchSlop : null) ?? 8;
		this.originalOverScrollMode = list.OverScrollMode;
		list.OverScrollMode = OverScrollMode.Never;
		list.AddOnItemTouchListener(this);
	}

	/// <summary>
	/// Hides the indicator: the list goes back up.
	/// </summary>
	/// <param name="completed">Runs at the end of the movement.</param>
	public void Collapse(Action completed) => this.MoveTo(0, completed);

	/// <summary>
	/// Shows the indicator of a refresh that did not start with a pull, at its height.
	/// </summary>
	/// <param name="animated">Whether to animate the movement.</param>
	public void Expand(bool animated)
	{
		if (animated)
		{
			this.MoveTo(this.owner.IndicatorHeight, null);
		}
		else
		{
			this.StopAnimation();
			this.SetGap(this.owner.IndicatorHeight);
		}
	}

	/// <summary>
	/// Detaches from the list and puts it back in its place.
	/// </summary>
	public void Detach()
	{
		this.StopAnimation();
		this.list.RemoveOnItemTouchListener(this);
		this.list.OverScrollMode = this.originalOverScrollMode;
		this.list.TranslationY = 0;
		this.gap = 0;
	}

	/// <summary>
	/// Decides whether a gesture is a pull: list at its top, finger down beyond the slop, mostly vertical.
	/// </summary>
	/// <param name="recyclerView">The list.</param>
	/// <param name="e">The touch.</param>
	/// <returns><see langword="true"/> to take the following touches.</returns>
	public bool OnInterceptTouchEvent(RecyclerView recyclerView, MotionEvent e)
	{
		switch (e.ActionMasked)
		{
			case MotionEventActions.Down:
				this.startX = e.RawX;
				this.startY = e.RawY;
				this.pulling = false;
				return false;

			case MotionEventActions.Move when !this.pulling:
				float dy = e.RawY - this.startY;
				float dx = e.RawX - this.startX;

				if (dy > this.touchSlop && dy > Math.Abs(dx) && !recyclerView.CanScrollVertically(-1)
					&& this.owner.CanStartPull && this.owner.Tracker.TryBeginPull())
				{
					this.StopAnimation();
					this.pulling = true;
					this.startY = e.RawY;
					recyclerView.Parent?.RequestDisallowInterceptTouchEvent(true);
					return true;
				}

				return false;

			default:
				return this.pulling;
		}
	}

	/// <summary>
	/// Follows the pull and ends it at the release.
	/// </summary>
	/// <param name="recyclerView">The list.</param>
	/// <param name="e">The touch.</param>
	public void OnTouchEvent(RecyclerView recyclerView, MotionEvent e)
	{
		if (!this.pulling)
		{
			return;
		}

		switch (e.ActionMasked)
		{
			case MotionEventActions.Move:
				// Screen coordinates: the list moves under the finger
				double distance = Math.Max(0, (e.RawY - this.startY) / this.density) * this.owner.PullResistance;
				distance = Math.Min(distance, this.owner.MaximumPull);
				this.owner.Tracker.Pull(distance);
				this.SetGap(distance);
				break;

			case MotionEventActions.Up:
			case MotionEventActions.Cancel:
				this.pulling = false;
				bool refreshing = this.owner.Tracker.Release();
				this.MoveTo(refreshing ? this.owner.IndicatorHeight : 0, null);
				break;
		}
	}

	/// <summary>
	/// A child asked not to intercept: nothing to do, the pull starts only at the top.
	/// </summary>
	/// <param name="disallowIntercept">Whether to stop intercepting.</param>
	public void OnRequestDisallowInterceptTouchEvent(bool disallowIntercept)
	{
	}

	/// <summary>
	/// Moves the list (push mode only) and tells the control the space for the indicator.
	/// </summary>
	/// <param name="value">The space, in device independent units.</param>
	private void SetGap(double value)
	{
		this.gap = value;
		this.list.TranslationY = this.owner.Mode == PullMode.Push ? (float)(value * this.density) : 0;
		this.owner.OnPlatformGap(value);
	}

	/// <summary>
	/// Moves the list to a position with an animation.
	/// </summary>
	/// <param name="target">The final space above the list, in device independent units.</param>
	/// <param name="completed">Runs at the end, or <see langword="null"/>.</param>
	private void MoveTo(double target, Action? completed)
	{
		this.StopAnimation();
		double from = this.gap;

		if (Math.Abs(from - target) < 0.5)
		{
			this.SetGap(target);
			completed?.Invoke();
			return;
		}

		var move = ValueAnimator.OfFloat((float)from, (float)target)!;
		move.SetDuration(SettleMilliseconds);
		move.SetInterpolator(new DecelerateInterpolator());
		move.Update += (_, args) => this.SetGap((float)args.Animation.AnimatedValue!);
		move.AnimationEnd += (_, _) =>
		{
			if (this.animator == move)
			{
				this.animator = null;
				completed?.Invoke();
			}
		};
		this.animator = move;
		move.Start();
	}

	/// <summary>
	/// Stops the running movement, without running what was waiting for its end (Android raises the end event on a
	/// cancel too).
	/// </summary>
	private void StopAnimation()
	{
		ValueAnimator? running = this.animator;
		this.animator = null;
		running?.Cancel();
	}
}
