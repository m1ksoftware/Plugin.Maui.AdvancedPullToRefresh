// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

using Android.App;
using Android.Content.PM;
using Android.OS;
using AndroidX.Activity;

namespace AdvancedPullToRefresh.Showcase;

/// <summary>
/// The Android activity of the app, edge-to-edge.
/// </summary>
[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
	/// <summary>
	/// Creates the activity and draws it edge-to-edge, as on Android 15 and later.
	/// </summary>
	/// <param name="savedInstanceState">The saved state.</param>
	protected override void OnCreate(Bundle? savedInstanceState)
	{
		base.OnCreate(savedInstanceState);
		EdgeToEdge.Enable(this);
	}
}
