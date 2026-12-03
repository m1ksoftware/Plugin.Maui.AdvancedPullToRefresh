// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

using AdvancedPullToRefresh.Showcase.ViewModels;

namespace AdvancedPullToRefresh.Showcase.Pages;

/// <summary>
/// An indicator written in code: <see cref="Indicators.ArrowIndicator"/>.
/// </summary>
public partial class ArrowPage : ContentPage
{
	/// <summary>
	/// Initializes a new instance of the <see cref="ArrowPage"/> class.
	/// </summary>
	public ArrowPage()
	{
		InitializeComponent();
		BindingContext = Feed;
	}

	/// <summary>
	/// Gets the feed of the demo.
	/// </summary>
	public FeedViewModel Feed { get; } = new();
}
