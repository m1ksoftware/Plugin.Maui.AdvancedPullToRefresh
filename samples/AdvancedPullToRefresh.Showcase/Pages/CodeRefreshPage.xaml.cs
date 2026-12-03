// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

using AdvancedPullToRefresh.Showcase.ViewModels;

namespace AdvancedPullToRefresh.Showcase.Pages;

/// <summary>
/// A refresh started from code: the first load of an empty feed and a toolbar button show the indicator.
/// </summary>
public partial class CodeRefreshPage : ContentPage
{
	/// <summary>
	/// The feed, empty until the first load.
	/// </summary>
	private readonly FeedViewModel feed = new(initialCount: 0);

	/// <summary>
	/// Whether the first load ran.
	/// </summary>
	private bool loaded;

	/// <summary>
	/// Initializes a new instance of the <see cref="CodeRefreshPage"/> class.
	/// </summary>
	public CodeRefreshPage()
	{
		InitializeComponent();
		BindingContext = this.feed;
	}

	/// <summary>
	/// The first time, loads the feed from code: the indicator shows the load.
	/// </summary>
	protected override async void OnAppearing()
	{
		base.OnAppearing();

		if (!this.loaded)
		{
			this.loaded = true;
			await this.feed.RefreshFromCodeAsync();
		}
	}
}
