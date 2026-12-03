// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

using Android.App;
using Android.Runtime;

namespace AdvancedPullToRefresh.Showcase;

/// <summary>
/// The Android application.
/// </summary>
[Application]
public class MainApplication : MauiApplication
{
	/// <summary>
	/// Initializes a new instance of the <see cref="MainApplication"/> class.
	/// </summary>
	/// <param name="handle">The handle of the Java object.</param>
	/// <param name="ownership">The ownership of the handle.</param>
	public MainApplication(IntPtr handle, JniHandleOwnership ownership)
		: base(handle, ownership)
	{
	}

	/// <summary>
	/// Creates the MAUI app.
	/// </summary>
	/// <returns>The app.</returns>
	protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}
