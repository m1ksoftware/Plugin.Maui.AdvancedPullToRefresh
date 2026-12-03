// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

namespace Plugin.Maui.AdvancedPullToRefresh;

/// <summary>
/// How the indicator comes into view in push mode (<see cref="PullToRefreshView.IndicatorMotion"/>).
/// </summary>
public enum IndicatorMotion
{
	/// <summary>
	/// The indicator moves with the content, attached to its top: its bottom edge appears first.
	/// </summary>
	Slide,

	/// <summary>
	/// The indicator stays still at the top and the content uncovers it: its top edge appears first, so a ring at the
	/// top of the indicator is visible from the beginning of the pull.
	/// </summary>
	Pinned,
}
