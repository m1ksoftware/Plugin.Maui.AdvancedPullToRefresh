// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

using Android.Content;
using Android.Graphics;
using Android.Graphics.Drawables;
using Android.Widget;
using Microsoft.Maui.Platform;
using AColor = Android.Graphics.Color;
using APaint = Android.Graphics.Paint;
using ARectF = Android.Graphics.RectF;
using AView = Android.Views.View;
using ViewStates = Android.Views.ViewStates;

namespace Plugin.Maui.AdvancedPullToRefresh.Platforms.Android;

/// <summary>
/// Android: the ring. The circle and the arc that grows while pulling are drawn by the view; while refreshing, a
/// turning arc (<c>AnimatedVectorDrawable</c>, animated on the RenderThread) takes the place of the growing arc.
/// </summary>
public class RefreshRingView : FrameLayout
{
	/// <summary>
	/// Draws circle and growing arc.
	/// </summary>
	private readonly ArcView arcView;

	/// <summary>
	/// Shows the turning arc.
	/// </summary>
	private readonly ImageView spinView;

	/// <summary>
	/// The turning arc, from the resources of the library.
	/// </summary>
	private readonly AnimatedVectorDrawable? spin;

	/// <summary>
	/// Whether the arc turns.
	/// </summary>
	private bool spinning;

	/// <summary>
	/// Initializes a new instance of the <see cref="RefreshRingView"/> class.
	/// </summary>
	/// <param name="context">The Android context.</param>
	public RefreshRingView(Context context)
		: base(context)
	{
		this.arcView = new ArcView(context);
		this.spinView = new ImageView(context) { Visibility = ViewStates.Invisible };
		this.spinView.SetScaleType(ImageView.ScaleType.FitCenter!);

		// By name: the resource designer of a library is not the one of the app
		int id = context.Resources?.GetIdentifier("appr_ring_spin", "drawable", context.PackageName) ?? 0;

		if (id != 0 && context.GetDrawable(id)?.Mutate() is AnimatedVectorDrawable drawable)
		{
			this.spin = drawable;
			this.spinView.SetImageDrawable(drawable);
		}

		AddView(this.arcView, new LayoutParams(LayoutParams.MatchParent, LayoutParams.MatchParent));
		AddView(this.spinView, new LayoutParams(LayoutParams.MatchParent, LayoutParams.MatchParent));
		ImportantForAccessibility = global::Android.Views.ImportantForAccessibility.No;
	}

	/// <summary>
	/// Applies the properties of the ring.
	/// </summary>
	/// <param name="progress">The part of the circle drawn, from 0 to 1.</param>
	/// <param name="isSpinning">Whether the arc turns.</param>
	/// <param name="color">The color of the arc.</param>
	/// <param name="trackColor">The color of the circle.</param>
	/// <param name="thickness">The width of the line, in device independent units.</param>
	public void Update(double progress, bool isSpinning, Microsoft.Maui.Graphics.Color color, Microsoft.Maui.Graphics.Color trackColor, double thickness)
	{
		float density = Resources?.DisplayMetrics?.Density ?? 1;
		AColor arc = color.ToPlatform();
		this.arcView.Set(isSpinning ? 0 : progress, arc, trackColor.ToPlatform(), (float)(thickness * density));
		this.spin?.SetTint(arc.ToArgb());

		if (isSpinning != this.spinning)
		{
			this.spinning = isSpinning;
			this.spinView.Visibility = isSpinning ? ViewStates.Visible : ViewStates.Invisible;
			this.UpdateAnimation();
		}
	}

	/// <summary>
	/// Starts the turning arc again when the view comes back in a window.
	/// </summary>
	protected override void OnAttachedToWindow()
	{
		base.OnAttachedToWindow();
		this.UpdateAnimation();
	}

	/// <summary>
	/// Stops the turning arc when the view leaves the window.
	/// </summary>
	protected override void OnDetachedFromWindow()
	{
		this.spin?.Stop();
		base.OnDetachedFromWindow();
	}

	/// <summary>
	/// Starts or stops the turning arc with the visibility of the view.
	/// </summary>
	/// <param name="changedView">The view whose visibility changed.</param>
	/// <param name="visibility">The new visibility.</param>
	protected override void OnVisibilityChanged(AView changedView, ViewStates visibility)
	{
		base.OnVisibilityChanged(changedView, visibility);
		this.UpdateAnimation();
	}

	/// <summary>
	/// Runs the turning arc only while spinning and shown.
	/// </summary>
	private void UpdateAnimation()
	{
		if (this.spin == null)
		{
			// Called by the base constructor, before the drawable exists
			return;
		}

		if (this.spinning && IsAttachedToWindow && IsShown)
		{
			if (!this.spin.IsRunning)
			{
				this.spin.Start();
			}
		}
		else
		{
			this.spin.Stop();
		}
	}

	/// <summary>
	/// Draws the circle and the arc that grows from the top.
	/// </summary>
	private sealed class ArcView : AView
	{
		/// <summary>
		/// The paint of the circle.
		/// </summary>
		private readonly APaint trackPaint = new(PaintFlags.AntiAlias) { StrokeCap = APaint.Cap.Round };

		/// <summary>
		/// The paint of the arc.
		/// </summary>
		private readonly APaint arcPaint = new(PaintFlags.AntiAlias) { StrokeCap = APaint.Cap.Round };

		/// <summary>
		/// The rectangle of the circle.
		/// </summary>
		private readonly ARectF bounds = new();

		/// <summary>
		/// The part of the circle drawn.
		/// </summary>
		private double progress;

		/// <summary>
		/// Initializes a new instance of the <see cref="ArcView"/> class.
		/// </summary>
		/// <param name="context">The Android context.</param>
		public ArcView(Context context)
			: base(context)
		{
			this.trackPaint.SetStyle(APaint.Style.Stroke);
			this.arcPaint.SetStyle(APaint.Style.Stroke);
		}

		/// <summary>
		/// Sets what to draw and redraws.
		/// </summary>
		/// <param name="value">The part of the circle covered by the arc, from 0 to 1.</param>
		/// <param name="arcColor">The color of the arc.</param>
		/// <param name="trackColor">The color of the circle.</param>
		/// <param name="width">The width of the line, in pixels.</param>
		public void Set(double value, AColor arcColor, AColor trackColor, float width)
		{
			this.progress = value;
			this.arcPaint.Color = arcColor;
			this.trackPaint.Color = trackColor;
			this.arcPaint.StrokeWidth = width;
			this.trackPaint.StrokeWidth = width;
			Invalidate();
		}

		/// <summary>
		/// Draws the circle and the arc.
		/// </summary>
		/// <param name="canvas">The canvas.</param>
		protected override void OnDraw(Canvas canvas)
		{
			base.OnDraw(canvas);

			float inset = this.trackPaint.StrokeWidth / 2;
			float size = Math.Min(Width, Height);
			float left = ((Width - size) / 2) + inset;
			float top = ((Height - size) / 2) + inset;
			this.bounds.Set(left, top, left + size - (2 * inset), top + size - (2 * inset));
			canvas.DrawArc(this.bounds, 0, 360, false, this.trackPaint);

			if (this.progress > 0)
			{
				canvas.DrawArc(this.bounds, -90, (float)(this.progress * 360), false, this.arcPaint);
			}
		}
	}
}
