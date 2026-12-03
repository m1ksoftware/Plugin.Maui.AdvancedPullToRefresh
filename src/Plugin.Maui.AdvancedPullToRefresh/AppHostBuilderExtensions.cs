// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

using Plugin.Maui.AdvancedPullToRefresh.Handlers;

namespace Plugin.Maui.AdvancedPullToRefresh;

/// <summary>
/// Registers the library in a .NET MAUI app.
/// </summary>
public static class AppHostBuilderExtensions
{
	/// <summary>
	/// Registers the handlers of the library: call it in <c>MauiProgram.CreateMauiApp</c>.
	/// </summary>
	/// <param name="builder">The builder of the app.</param>
	/// <returns>The same builder.</returns>
	public static MauiAppBuilder UseAdvancedPullToRefresh(this MauiAppBuilder builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.ConfigureMauiHandlers(handlers => handlers.AddHandler<RefreshRing, RefreshRingHandler>());
		return builder;
	}
}
