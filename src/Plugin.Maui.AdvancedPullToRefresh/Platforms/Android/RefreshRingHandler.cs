// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

namespace Plugin.Maui.AdvancedPullToRefresh.Handlers;

/// <summary>
/// Android part of the handler of <see cref="RefreshRing"/>.
/// </summary>
public partial class RefreshRingHandler
{
	/// <summary>
	/// Creates the native ring.
	/// </summary>
	/// <returns>The native view.</returns>
	protected override Platforms.Android.RefreshRingView CreatePlatformView() => new(Context);
}
