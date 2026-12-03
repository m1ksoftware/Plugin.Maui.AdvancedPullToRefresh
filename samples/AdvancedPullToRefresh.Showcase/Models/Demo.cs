// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

using AdvancedPullToRefresh.Showcase.Pages;

namespace AdvancedPullToRefresh.Showcase.Models;

/// <summary>
/// A demo of the catalog.
/// </summary>
/// <param name="Title">The title.</param>
/// <param name="Description">What the demo shows.</param>
/// <param name="Tag">The feature shown, in a word or two.</param>
/// <param name="Route">The route of the page.</param>
/// <param name="PageType">The page.</param>
public sealed record Demo(string Title, string Description, string Tag, string Route, Type PageType)
{
	/// <summary>
	/// Gets the demos, in the order of the catalog.
	/// </summary>
	public static IReadOnlyList<Demo> All { get; } =
	[
		new("Default ring", "No template: the RefreshRing fills while you pull and spins while refreshing.", "Zero config", "default", typeof(DefaultRingPage)),
		new("Your brand", "A ring around your logo, texts for every phase and the time of the last update. The list uncovers it from the top.", "Template · Pinned", "brand", typeof(BrandPage)),
		new("Turning arrow", "An arrow that turns past the threshold, then a spinner: animations in code.", "IPullToRefreshIndicator", "arrow", typeof(ArrowPage)),
		new("Bouncing dots", "Three dots that appear while pulling and bounce while refreshing.", "Animation", "dots", typeof(DotsPage)),
		new("Overlay", "The list stays still and a floating indicator comes down over it, as in Material Design.", "Mode=Overlay", "overlay", typeof(OverlayPage)),
		new("Header over the list", "A translucent header drawn over the list: the indicator appears under it.", "IndicatorOffset", "header", typeof(HeaderPage)),
		new("Refresh from code", "The first load and a button show the same indicator; the result stays visible for a moment.", "IsRefreshing", "code", typeof(CodeRefreshPage)),
		new("Playground", "Every property live, with the events of the control.", "All the options", "playground", typeof(PlaygroundPage)),
	];
}
