// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

using CoreGraphics;
using Foundation;
using UIKit;

namespace Plugin.Maui.AdvancedPullToRefresh.Platforms.iOS;

/// <summary>
/// iOS: follows the pull on the scroll view of the list and gives the haptic feedback at the threshold. In push mode
/// the pull is the bounce of the list beyond its top, and the space of the indicator is kept during the refresh with a
/// top content inset (like <c>UIRefreshControl</c>); in overlay the list is held at its top, the pull is the movement
/// of the finger and the indicator is moved by the control.
/// </summary>
internal sealed class PullScrollObserver : IDisposable
{
	/// <summary>
	/// Duration of the animations of the inset.
	/// </summary>
	private const double InsetAnimationSeconds = 0.25;

	/// <summary>
	/// The scroll view of the list.
	/// </summary>
	private readonly UIScrollView scrollView;

	/// <summary>
	/// The control.
	/// </summary>
	private readonly PullToRefreshView owner;

	/// <summary>
	/// The observation of the offset of the scroll view.
	/// </summary>
	private readonly IDisposable offsetObserver;

	/// <summary>
	/// The target added to the pan gesture of the scroll view.
	/// </summary>
	private readonly NSObject panTarget;

	/// <summary>
	/// The feedback at the threshold.
	/// </summary>
	private readonly UIImpactFeedbackGenerator haptic;

	/// <summary>
	/// The top inset added for the refresh (push mode).
	/// </summary>
	private nfloat heldInset;

	/// <summary>
	/// Whether the observer itself is moving the offset (its changes are not a pull).
	/// </summary>
	private bool adjusting;

	/// <summary>
	/// The translation of the finger where the pull in overlay started.
	/// </summary>
	private double overlayStart;

	/// <summary>
	/// Initializes a new instance of the <see cref="PullScrollObserver"/> class.
	/// </summary>
	/// <param name="scrollView">The scroll view of the list.</param>
	/// <param name="owner">The control.</param>
	public PullScrollObserver(UIScrollView scrollView, PullToRefreshView owner)
	{
		this.scrollView = scrollView;
		this.owner = owner;
		this.haptic = OperatingSystem.IsIOSVersionAtLeast(17, 5)
			? UIImpactFeedbackGenerator.GetFeedbackGenerator(UIImpactFeedbackStyle.Light, scrollView)
			: new UIImpactFeedbackGenerator(UIImpactFeedbackStyle.Light);
		this.offsetObserver = scrollView.AddObserver("contentOffset", NSKeyValueObservingOptions.New, _ => this.OnOffsetChanged());
		this.panTarget = scrollView.PanGestureRecognizer.AddTarget(this.OnPan);
		owner.Tracker.Armed += this.OnArmed;
	}

	/// <summary>
	/// Gets a value indicating whether the pull holds the list (overlay) instead of following its bounce.
	/// </summary>
	private bool IsOverlay => this.owner.Mode == PullMode.Overlay && this.heldInset <= 0;

	/// <summary>
	/// Shows the indicator of a refresh that did not start with a pull. In push mode the space is kept with the inset
	/// and, if the list is at its top, the list moves down to show it (like <c>UIRefreshControl</c>).
	/// </summary>
	/// <param name="animated">Whether to animate the movement.</param>
	public void Expand(bool animated)
	{
		double height = this.owner.IndicatorHeight;

		if (this.IsOverlay)
		{
			if (animated)
			{
				this.owner.AnimateGap(height, null);
			}
			else
			{
				this.owner.OnPlatformGap(height);
			}

			return;
		}

		if (this.heldInset > 0)
		{
			return;
		}

		bool atTop = this.Gap() > -1;
		nfloat hold = (nfloat)height;
		this.heldInset = hold;

		// The offset does not change with the inset: the list stays where it is, the indicator still hidden
		UIEdgeInsets inset = this.scrollView.ContentInset;
		inset.Top += hold;
		this.scrollView.ContentInset = inset;

		if (atTop)
		{
			// An animated scroll reports every step of the offset: the indicator follows the list
			this.scrollView.SetContentOffset(new CGPoint(this.scrollView.ContentOffset.X, -this.scrollView.AdjustedContentInset.Top), animated);
		}
	}

	/// <summary>
	/// Hides the indicator: the inset of the refresh goes away with an animation (push), or the indicator goes back up
	/// (overlay).
	/// </summary>
	/// <param name="completed">Runs at the end of the animation.</param>
	public void Collapse(Action completed)
	{
		if (this.heldInset <= 0)
		{
			if (this.owner.Gap > 0)
			{
				this.owner.AnimateGap(0, completed);
			}
			else
			{
				completed();
			}

			return;
		}

		nfloat held = this.heldInset;
		this.heldInset = 0;
		UIView.Animate(
			InsetAnimationSeconds,
			0,
			UIViewAnimationOptions.CurveEaseOut | UIViewAnimationOptions.BeginFromCurrentState,
			() =>
			{
				UIEdgeInsets inset = this.scrollView.ContentInset;
				inset.Top -= held;
				this.scrollView.ContentInset = inset;
			},
			completed);
	}

	/// <summary>
	/// Detaches from the scroll view and removes the inset of the refresh.
	/// </summary>
	public void Dispose()
	{
		this.owner.Tracker.Armed -= this.OnArmed;
		this.offsetObserver.Dispose();
		this.scrollView.PanGestureRecognizer.RemoveTarget(this.panTarget, null);

		if (this.heldInset > 0)
		{
			UIEdgeInsets inset = this.scrollView.ContentInset;
			inset.Top -= this.heldInset;
			this.scrollView.ContentInset = inset;
			this.heldInset = 0;
		}
	}

	/// <summary>
	/// Returns the space above the content: how far the list is beyond its top, without the inset of the refresh.
	/// </summary>
	/// <returns>The space, in points (negative when the list is scrolled).</returns>
	private double Gap()
		=> -(this.scrollView.ContentOffset.Y + this.scrollView.AdjustedContentInset.Top - this.heldInset);

	/// <summary>
	/// Returns the vertical movement of the finger since the drag started.
	/// </summary>
	/// <returns>The movement, in points.</returns>
	private double PanTranslation()
		=> this.scrollView.PanGestureRecognizer.TranslationInView(this.scrollView.Superview ?? this.scrollView).Y;

	/// <summary>
	/// Handles a change of the offset of the list.
	/// </summary>
	private void OnOffsetChanged()
	{
		if (this.adjusting)
		{
			return;
		}

		if (this.IsOverlay)
		{
			this.OnOverlayOffsetChanged();
			return;
		}

		// Push: the space for the indicator; while the finger drags beyond the top, the pull
		double gap = this.Gap();
		this.owner.OnPlatformGap(gap);

		PullToRefreshTracker tracker = this.owner.Tracker;

		if (!this.scrollView.Tracking)
		{
			return;
		}

		if (gap > 0 && this.owner.CanStartPull && tracker.TryBeginPull())
		{
			this.haptic.Prepare();
		}

		tracker.Pull(gap);
	}

	/// <summary>
	/// Handles a change of the offset in overlay mode: the finger dragging the list beyond its top starts the pull;
	/// during the pull the list is held at its top and the movement of the finger, with resistance, moves the
	/// indicator.
	/// </summary>
	private void OnOverlayOffsetChanged()
	{
		PullToRefreshTracker tracker = this.owner.Tracker;

		if (tracker.State is not (PullState.Pulling or PullState.Armed))
		{
			double beyond = this.Gap();

			if (!this.scrollView.Tracking || beyond <= 0 || !this.owner.CanStartPull || !tracker.TryBeginPull())
			{
				return;
			}

			this.owner.StopGapAnimation();
			this.overlayStart = this.PanTranslation() - beyond;
			this.haptic.Prepare();
		}

		this.HoldAtTop();
		double distance = Math.Clamp((this.PanTranslation() - this.overlayStart) * this.owner.PullResistance, 0, this.owner.MaximumPull);
		tracker.Pull(distance);
		this.owner.OnPlatformGap(distance);
	}

	/// <summary>
	/// Keeps the list at its top (overlay), without taking it for a pull.
	/// </summary>
	private void HoldAtTop()
	{
		nfloat top = -this.scrollView.AdjustedContentInset.Top;

		if (this.scrollView.ContentOffset.Y == top)
		{
			return;
		}

		this.adjusting = true;
		this.scrollView.ContentOffset = new CGPoint(this.scrollView.ContentOffset.X, top);
		this.adjusting = false;
	}

	/// <summary>
	/// Handles the end of the drag: past the threshold the refresh starts and the indicator stays at its height;
	/// otherwise it goes away.
	/// </summary>
	private void OnPan()
	{
		UIGestureRecognizerState state = this.scrollView.PanGestureRecognizer.State;

		if (state is not (UIGestureRecognizerState.Ended or UIGestureRecognizerState.Cancelled or UIGestureRecognizerState.Failed))
		{
			return;
		}

		PullToRefreshTracker tracker = this.owner.Tracker;

		if (this.IsOverlay)
		{
			if (tracker.State is not (PullState.Pulling or PullState.Armed))
			{
				return;
			}

			// Stops the deceleration of the list, held at its top
			this.scrollView.SetContentOffset(this.scrollView.ContentOffset, false);
			bool started = tracker.Release();
			this.owner.AnimateGap(started ? this.owner.IndicatorHeight : 0, null);
			return;
		}

		if (!tracker.Release())
		{
			return;
		}

		nfloat hold = (nfloat)this.owner.IndicatorHeight;
		this.heldInset = hold;
		UIView.Animate(
			InsetAnimationSeconds,
			0,
			UIViewAnimationOptions.CurveEaseOut | UIViewAnimationOptions.BeginFromCurrentState,
			() =>
			{
				UIEdgeInsets inset = this.scrollView.ContentInset;
				inset.Top += hold;
				this.scrollView.ContentInset = inset;
			},
			() => { });
	}

	/// <summary>
	/// Plays a light haptic feedback when the pull passes the threshold, like the system pull-to-refresh.
	/// </summary>
	/// <param name="sender">The tracker.</param>
	/// <param name="e">Not used.</param>
	private void OnArmed(object? sender, EventArgs e)
	{
		if (this.owner.IsHapticFeedbackEnabled)
		{
			this.haptic.ImpactOccurred();
		}
	}
}
