// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

using Foundation;

namespace AdvancedPullToRefresh.Showcase;

/// <summary>
/// The iOS application delegate.
/// </summary>
[Register("AppDelegate")]
public class AppDelegate : MauiUIApplicationDelegate
{
	/// <summary>
	/// Creates the MAUI app.
	/// </summary>
	/// <returns>The app.</returns>
	protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}
