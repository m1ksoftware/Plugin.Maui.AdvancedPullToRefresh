// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

using CoreAnimation;
using CoreGraphics;
using Foundation;
using Microsoft.Maui.Platform;
using UIKit;

namespace Plugin.Maui.AdvancedPullToRefresh.Platforms.iOS;

/// <summary>
/// iOS: the ring with two shape layers (circle and arc). The rotation is a Core Animation animation, run by the render
/// server: it keeps turning while the main thread is busy.
/// </summary>
public class RefreshRingView : UIView
{
	/// <summary>
	/// The key of the rotation animation.
	/// </summary>
	private const string SpinKey = "appr.spin";

	/// <summary>
	/// The full circle.
	/// </summary>
	private readonly CAShapeLayer track = new() { FillColor = null };

	/// <summary>
	/// The arc.
	/// </summary>
	private readonly CAShapeLayer arc = new() { FillColor = null, LineCap = CAShapeLayer.CapRound };

	/// <summary>
	/// Whether the arc turns.
	/// </summary>
	private bool spinning;

	/// <summary>
	/// Initializes a new instance of the <see cref="RefreshRingView"/> class.
	/// </summary>
	public RefreshRingView()
	{
		Layer.AddSublayer(this.track);
		Layer.AddSublayer(this.arc);
		IsAccessibilityElement = false;
	}

	/// <summary>
	/// Applies the properties of the ring.
	/// </summary>
	/// <param name="progress">The part of the circle drawn, from 0 to 1.</param>
	/// <param name="isSpinning">Whether the arc turns.</param>
	/// <param name="color">The color of the arc.</param>
	/// <param name="trackColor">The color of the circle.</param>
	/// <param name="thickness">The width of the line.</param>
	public void Update(double progress, bool isSpinning, Color color, Color trackColor, double thickness)
	{
		CATransaction.Begin();
		CATransaction.DisableActions = true;
		this.track.StrokeColor = trackColor.ToCGColor();
		this.arc.StrokeColor = color.ToCGColor();
		this.track.LineWidth = (nfloat)thickness;
		this.arc.LineWidth = (nfloat)thickness;
		this.arc.StrokeEnd = (nfloat)(isSpinning ? RefreshRing.SpinningArc : progress);
		CATransaction.Commit();

		if (isSpinning != this.spinning)
		{
			this.spinning = isSpinning;
			this.UpdateAnimation();
		}

		SetNeedsLayout();
	}

	/// <summary>
	/// Draws circle and arc in the bounds of the view, starting from the top.
	/// </summary>
	public override void LayoutSubviews()
	{
		base.LayoutSubviews();

		CGRect bounds = Bounds;
		nfloat radius = (nfloat)Math.Max(0, (Math.Min(bounds.Width, bounds.Height) - this.track.LineWidth) / 2);
		var center = new CGPoint(bounds.Width / 2, bounds.Height / 2);
		CGPath? path = UIBezierPath.FromArc(center, radius, (nfloat)(-Math.PI / 2), (nfloat)(Math.PI * 1.5), true).CGPath;

		CATransaction.Begin();
		CATransaction.DisableActions = true;
		this.track.Frame = bounds;
		this.arc.Frame = bounds;
		this.track.Path = path;
		this.arc.Path = path;
		CATransaction.Commit();
	}

	/// <summary>
	/// Starts the rotation again when the view comes back in a window (the system removes the animations).
	/// </summary>
	public override void MovedToWindow()
	{
		base.MovedToWindow();
		this.UpdateAnimation();
	}

	/// <summary>
	/// Starts or stops the rotation of the arc: one turn every 0.9 seconds.
	/// </summary>
	private void UpdateAnimation()
	{
		this.arc.RemoveAnimation(SpinKey);

		if (!this.spinning || Window == null)
		{
			return;
		}

		var rotation = CABasicAnimation.FromKeyPath("transform.rotation.z");
		rotation.From = NSNumber.FromDouble(0);
		rotation.To = NSNumber.FromDouble(Math.PI * 2);
		rotation.Duration = 0.9;
		rotation.RepeatCount = float.MaxValue;
		rotation.RemovedOnCompletion = false;
		this.arc.AddAnimation(rotation, SpinKey);
	}
}
