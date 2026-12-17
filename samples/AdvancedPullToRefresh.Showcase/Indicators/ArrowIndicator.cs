// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

using Plugin.Maui.AdvancedPullToRefresh;

namespace AdvancedPullToRefresh.Showcase.Indicators;

/// <summary>
/// An indicator written in code (<see cref="IPullToRefreshIndicator"/>): an arrow that turns when the pull passes the
/// threshold, then a spinner while refreshing.
/// </summary>
public sealed class ArrowIndicator : ContentView, IPullToRefreshIndicator
{
	/// <summary>
	/// The name of the rotation of the arrow.
	/// </summary>
	private const string TurnAnimation = "turn";

	/// <summary>
	/// The arrow.
	/// </summary>
	private readonly Image arrow = new() { Source = "arrow_down.png", WidthRequest = 22, HeightRequest = 22 };

	/// <summary>
	/// The spinner of the refresh.
	/// </summary>
	private readonly ActivityIndicator spinner = new() { WidthRequest = 22, HeightRequest = 22, IsVisible = false };

	/// <summary>
	/// The text of the phase.
	/// </summary>
	private readonly Label label = new() { Text = "Pull to refresh", FontSize = 14, VerticalOptions = LayoutOptions.Center };

	/// <summary>
	/// Initializes a new instance of the <see cref="ArrowIndicator"/> class.
	/// </summary>
	public ArrowIndicator()
	{
		// Colors of the palette of the app, light or dark
		this.spinner.SetDynamicResource(ActivityIndicator.ColorProperty, "Primary");
		this.label.SetDynamicResource(Label.TextColorProperty, "TextSecondary");

		var icon = new Grid { WidthRequest = 24, HeightRequest = 24 };
		icon.Add(this.arrow);
		icon.Add(this.spinner);

		Content = new HorizontalStackLayout
		{
			Spacing = 10,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center,
			Children = { icon, this.label },
		};
	}

	/// <inheritdoc/>
	public void OnPullChanged(double progress, double distance) => this.arrow.Opacity = 0.3 + (0.7 * progress);

	/// <inheritdoc/>
	public void OnStateChanged(PullState previous, PullState current)
	{
		switch (current)
		{
			case PullState.Pulling:
				this.Turn(0);
				this.label.Text = "Pull to refresh";
				break;

			case PullState.Armed:
				this.Turn(180);
				this.label.Text = "Release to refresh";
				break;

			case PullState.Refreshing:
				this.arrow.IsVisible = false;
				this.spinner.IsVisible = this.spinner.IsRunning = true;
				this.label.Text = "Refreshing…";
				break;

			case PullState.Completing:
				this.spinner.IsRunning = false;
				this.label.Text = "Done";
				break;

			default:
				this.AbortAnimation(TurnAnimation);
				this.arrow.Rotation = 0;
				this.arrow.IsVisible = true;
				this.spinner.IsVisible = false;
				this.label.Text = "Pull to refresh";
				break;
		}
	}

	/// <summary>
	/// Turns the arrow, with a short animation.
	/// </summary>
	/// <param name="angle">The final angle.</param>
	private void Turn(double angle)
		=> this.Animate(TurnAnimation, new Animation(v => this.arrow.Rotation = v, this.arrow.Rotation, angle, Easing.CubicOut), length: 160);
}
