// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

namespace Plugin.Maui.AdvancedPullToRefresh;

/// <summary>
/// A circular progress ring: the arc grows with <see cref="Progress"/> while pulling, and turns while
/// <see cref="IsSpinning"/>. The animation runs on the render thread of the platform (Core Animation on iOS,
/// <c>AnimatedVectorDrawable</c> on Android), so it keeps turning while the UI thread is busy.
/// </summary>
public class RefreshRing : View
{
	/// <summary>
	/// The bindable property of <see cref="Progress"/>.
	/// </summary>
	public static readonly BindableProperty ProgressProperty =
		BindableProperty.Create(nameof(Progress), typeof(double), typeof(RefreshRing), 0d, coerceValue: (_, v) => Math.Clamp((double)v, 0, 1));

	/// <summary>
	/// The bindable property of <see cref="IsSpinning"/>.
	/// </summary>
	public static readonly BindableProperty IsSpinningProperty =
		BindableProperty.Create(nameof(IsSpinning), typeof(bool), typeof(RefreshRing), false);

	/// <summary>
	/// The bindable property of <see cref="Color"/>.
	/// </summary>
	public static readonly BindableProperty ColorProperty =
		BindableProperty.Create(nameof(Color), typeof(Color), typeof(RefreshRing), Color.FromArgb("#5F6368"));

	/// <summary>
	/// The bindable property of <see cref="TrackColor"/>.
	/// </summary>
	public static readonly BindableProperty TrackColorProperty =
		BindableProperty.Create(nameof(TrackColor), typeof(Color), typeof(RefreshRing), Color.FromArgb("#E3E3E3"));

	/// <summary>
	/// The bindable property of <see cref="Thickness"/>.
	/// </summary>
	public static readonly BindableProperty ThicknessProperty =
		BindableProperty.Create(nameof(Thickness), typeof(double), typeof(RefreshRing), 3d);

	/// <summary>
	/// The part of the circle drawn by the arc while spinning.
	/// </summary>
	internal const double SpinningArc = 0.3;

	/// <summary>
	/// Gets or sets the part of the circle drawn, from 0 to 1 (ignored while spinning).
	/// </summary>
	public double Progress
	{
		get => (double)GetValue(ProgressProperty);
		set => SetValue(ProgressProperty, value);
	}

	/// <summary>
	/// Gets or sets a value indicating whether the arc turns (the refresh is running).
	/// </summary>
	public bool IsSpinning
	{
		get => (bool)GetValue(IsSpinningProperty);
		set => SetValue(IsSpinningProperty, value);
	}

	/// <summary>
	/// Gets or sets the color of the arc.
	/// </summary>
	public Color Color
	{
		get => (Color)GetValue(ColorProperty);
		set => SetValue(ColorProperty, value);
	}

	/// <summary>
	/// Gets or sets the color of the full circle behind the arc.
	/// </summary>
	public Color TrackColor
	{
		get => (Color)GetValue(TrackColorProperty);
		set => SetValue(TrackColorProperty, value);
	}

	/// <summary>
	/// Gets or sets the width of the line, in device independent units.
	/// </summary>
	public double Thickness
	{
		get => (double)GetValue(ThicknessProperty);
		set => SetValue(ThicknessProperty, value);
	}
}
