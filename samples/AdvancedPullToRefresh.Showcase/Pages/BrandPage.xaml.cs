// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

using AdvancedPullToRefresh.Showcase.ViewModels;

namespace AdvancedPullToRefresh.Showcase.Pages;

/// <summary>
/// A brand indicator: a ring around a logo, the text of the phase and the time of the last update.
/// </summary>
public partial class BrandPage : ContentPage
{
	/// <summary>
	/// Initializes a new instance of the <see cref="BrandPage"/> class.
	/// </summary>
	public BrandPage()
	{
		InitializeComponent();
		BindingContext = Feed;
	}

	/// <summary>
	/// Gets the feed of the demo.
	/// </summary>
	public FeedViewModel Feed { get; } = new();
}
