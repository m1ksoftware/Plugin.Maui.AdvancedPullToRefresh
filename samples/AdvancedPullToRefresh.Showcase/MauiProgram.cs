// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

using Plugin.Maui.AdvancedPullToRefresh;

namespace AdvancedPullToRefresh.Showcase;

/// <summary>
/// Creates the app.
/// </summary>
public static class MauiProgram
{
	/// <summary>
	/// Creates the app, with the handlers of the pull-to-refresh.
	/// </summary>
	/// <returns>The app.</returns>
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.UseAdvancedPullToRefresh();

		return builder.Build();
	}
}
