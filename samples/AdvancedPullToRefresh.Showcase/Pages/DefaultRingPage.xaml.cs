// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

using AdvancedPullToRefresh.Showcase.ViewModels;

namespace AdvancedPullToRefresh.Showcase.Pages;

/// <summary>
/// The demo without a template: the default <see cref="Plugin.Maui.AdvancedPullToRefresh.RefreshRing"/>.
/// </summary>
public partial class DefaultRingPage : ContentPage
{
	/// <summary>
	/// Initializes a new instance of the <see cref="DefaultRingPage"/> class.
	/// </summary>
	public DefaultRingPage()
	{
		InitializeComponent();
		BindingContext = Feed;
	}

	/// <summary>
	/// Gets the feed of the demo.
	/// </summary>
	public FeedViewModel Feed { get; } = new();
}
