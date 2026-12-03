// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

namespace Plugin.Maui.AdvancedPullToRefresh;

/// <summary>
/// How the indicator appears while pulling (<see cref="PullToRefreshView.Mode"/>).
/// </summary>
public enum PullMode
{
	/// <summary>
	/// The content moves down with the finger and the indicator appears in the space above it (like iOS).
	/// </summary>
	Push,

	/// <summary>
	/// The content stays still and the indicator comes down over it (like Material Design on Android).
	/// </summary>
	Overlay,
}
