// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

using AdvancedPullToRefresh.Showcase.ViewModels;

namespace AdvancedPullToRefresh.Showcase.Pages;

/// <summary>
/// Animations driven by the pull: <see cref="Indicators.BouncingDotsIndicator"/>.
/// </summary>
public partial class DotsPage : ContentPage
{
	/// <summary>
	/// Initializes a new instance of the <see cref="DotsPage"/> class.
	/// </summary>
	public DotsPage()
	{
		InitializeComponent();
		BindingContext = Feed;
	}

	/// <summary>
	/// Gets the feed of the demo.
	/// </summary>
	public FeedViewModel Feed { get; } = new();
}
