// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

using AdvancedPullToRefresh.Showcase.ViewModels;

namespace AdvancedPullToRefresh.Showcase.Pages;

/// <summary>
/// Overlay mode: the list stays still and a floating indicator comes down over it.
/// </summary>
public partial class OverlayPage : ContentPage
{
	/// <summary>
	/// Initializes a new instance of the <see cref="OverlayPage"/> class.
	/// </summary>
	public OverlayPage()
	{
		InitializeComponent();
		BindingContext = Feed;
	}

	/// <summary>
	/// Gets the feed of the demo.
	/// </summary>
	public FeedViewModel Feed { get; } = new();
}
