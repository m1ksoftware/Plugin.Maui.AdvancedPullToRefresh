// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

namespace Plugin.Maui.AdvancedPullToRefresh;

/// <summary>
/// The phases of a pull-to-refresh.
/// </summary>
public enum PullState
{
	/// <summary>
	/// Nothing is happening: the indicator is hidden.
	/// </summary>
	Idle,

	/// <summary>
	/// The user is pulling, not far enough yet: releasing now cancels.
	/// </summary>
	Pulling,

	/// <summary>
	/// The user pulled past the threshold: releasing now starts the refresh.
	/// </summary>
	Armed,

	/// <summary>
	/// The refresh is running: the ring spins and the content stays down.
	/// </summary>
	Refreshing,

	/// <summary>
	/// The refresh has ended: the content goes back up.
	/// </summary>
	Completing,
}
