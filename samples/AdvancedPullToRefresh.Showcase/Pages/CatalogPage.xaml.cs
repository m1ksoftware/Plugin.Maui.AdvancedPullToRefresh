// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

using System.Reflection;
using AdvancedPullToRefresh.Showcase.Models;

namespace AdvancedPullToRefresh.Showcase.Pages;

/// <summary>
/// The catalog of the demos, with the versions of .NET and MAUI the app runs on (the same app is built for .NET 10 and
/// .NET 11).
/// </summary>
public partial class CatalogPage : ContentPage
{
	/// <summary>
	/// Initializes a new instance of the <see cref="CatalogPage"/> class.
	/// </summary>
	public CatalogPage()
	{
		InitializeComponent();
		BindingContext = this;
	}

	/// <summary>
	/// Gets the demos.
	/// </summary>
	public IReadOnlyList<Demo> Demos => Demo.All;

	/// <summary>
	/// Gets the versions of .NET and MAUI and the platform.
	/// </summary>
	public string RuntimeInfo
	{
		get
		{
			string maui = typeof(Button).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion.Split('+')[0] ?? "?";
			return $".NET {Environment.Version} · MAUI {maui} · {DeviceInfo.Current.Platform} {DeviceInfo.Current.VersionString}";
		}
	}

	/// <summary>
	/// Opens the tapped demo.
	/// </summary>
	/// <param name="sender">The card of the demo.</param>
	/// <param name="e">Not used.</param>
	private async void OnDemoTapped(object? sender, TappedEventArgs e)
	{
		if ((sender as BindableObject)?.BindingContext is Demo demo)
		{
			await Shell.Current.GoToAsync(demo.Route);
		}
	}
}
