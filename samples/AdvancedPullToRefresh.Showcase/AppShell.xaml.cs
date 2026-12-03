// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

using AdvancedPullToRefresh.Showcase.Models;

namespace AdvancedPullToRefresh.Showcase;

/// <summary>
/// The shell: the catalog and a route for every demo. The environment variable <c>PTR_DEMO</c> opens a demo at start
/// (screenshots and recordings, e.g. <c>SIMCTL_CHILD_PTR_DEMO=code xcrun simctl launch …</c>).
/// </summary>
public partial class AppShell : Shell
{
	/// <summary>
	/// Initializes a new instance of the <see cref="AppShell"/> class.
	/// </summary>
	public AppShell()
	{
		InitializeComponent();

		foreach (Demo demo in Demo.All)
		{
			Routing.RegisterRoute(demo.Route, demo.PageType);
		}

		Loaded += this.OnLoaded;
	}

	/// <summary>
	/// Opens the demo asked by <c>PTR_DEMO</c>, if any.
	/// </summary>
	/// <param name="sender">The shell.</param>
	/// <param name="e">Not used.</param>
	private async void OnLoaded(object? sender, EventArgs e)
	{
		Loaded -= this.OnLoaded;
		string? route = Environment.GetEnvironmentVariable("PTR_DEMO");

		if (Demo.All.Any(d => d.Route == route))
		{
			await GoToAsync(route!);
		}
	}
}
