// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

using AdvancedPullToRefresh.Showcase.ViewModels;

namespace AdvancedPullToRefresh.Showcase.Pages;

/// <summary>
/// A header drawn over the list: <c>IndicatorOffset</c> places the indicator under it.
/// </summary>
public partial class HeaderPage : ContentPage
{
	/// <summary>
	/// Initializes a new instance of the <see cref="HeaderPage"/> class.
	/// </summary>
	public HeaderPage()
	{
		InitializeComponent();
		BindingContext = new FeedViewModel();
	}
}
