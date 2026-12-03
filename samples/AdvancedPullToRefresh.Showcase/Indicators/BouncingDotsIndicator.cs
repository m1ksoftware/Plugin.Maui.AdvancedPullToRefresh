// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

using Plugin.Maui.AdvancedPullToRefresh;
using Microsoft.Maui.Controls.Shapes;

namespace AdvancedPullToRefresh.Showcase.Indicators;

/// <summary>
/// An animated indicator (<see cref="IPullToRefreshIndicator"/>): three dots appear one after the other while pulling,
/// and bounce while refreshing.
/// </summary>
public sealed class BouncingDotsIndicator : ContentView, IPullToRefreshIndicator
{
	/// <summary>
	/// The name of the bounce.
	/// </summary>
	private const string BounceAnimation = "bounce";

	/// <summary>
	/// The dots.
	/// </summary>
	private readonly Border[] dots;

	/// <summary>
	/// Whether the dots bounce.
	/// </summary>
	private bool bouncing;

	/// <summary>
	/// Initializes a new instance of the <see cref="BouncingDotsIndicator"/> class.
	/// </summary>
	public BouncingDotsIndicator()
	{
		string[] colors = ["#FF8A5B", "#F2476A", "#5B5BF7"];
		this.dots = colors.Select(c => new Border
		{
			WidthRequest = 14,
			HeightRequest = 14,
			StrokeThickness = 0,
			StrokeShape = new RoundRectangle { CornerRadius = 7 },
			BackgroundColor = Color.FromArgb(c),
			Opacity = 0,
			Scale = 0.3,
		}).ToArray();

		var row = new HorizontalStackLayout { Spacing = 12, HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center };

		foreach (Border dot in this.dots)
		{
			row.Add(dot);
		}

		Content = row;
	}

	/// <inheritdoc/>
	public void OnPullChanged(double progress, double distance)
	{
		// Each dot takes a third of the way to the threshold
		for (int i = 0; i < this.dots.Length; i++)
		{
			double local = Math.Clamp((progress * this.dots.Length) - i, 0, 1);
			this.dots[i].Opacity = local;
			this.dots[i].Scale = 0.3 + (0.7 * local);
		}
	}

	/// <inheritdoc/>
	public void OnStateChanged(PullState previous, PullState current)
	{
		if (current == PullState.Refreshing)
		{
			this.StartBounce();
		}
		else if (current is PullState.Completing or PullState.Idle)
		{
			this.bouncing = false;
			this.AbortAnimation(BounceAnimation);

			foreach (Border dot in this.dots)
			{
				dot.TranslationY = 0;
			}
		}
	}

	/// <summary>
	/// Starts the bounce: the dots jump one after the other, forever.
	/// </summary>
	private void StartBounce()
	{
		this.bouncing = true;

		foreach (Border dot in this.dots)
		{
			dot.Opacity = 1;
			dot.Scale = 1;
		}

		var bounce = new Animation();

		for (int i = 0; i < this.dots.Length; i++)
		{
			Border dot = this.dots[i];
			double start = i * 0.18;
			bounce.Add(start, start + 0.5, new Animation(v => dot.TranslationY = -12 * Math.Sin(v * Math.PI), 0, 1));
		}

		bounce.Commit(this, BounceAnimation, length: 900, repeat: () => this.bouncing);
	}
}
