// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

namespace Plugin.Maui.AdvancedPullToRefresh;

/// <summary>
/// Optional: implemented by the root view of a custom indicator that wants to react in code to the pull, e.g. to run
/// its own animations (turn an arrow, start a Lottie animation when the refresh begins). The same information is also
/// available through the bindings of <see cref="PullIndicatorContext"/>.
/// </summary>
public interface IPullToRefreshIndicator
{
	/// <summary>
	/// Called at every movement of the pull.
	/// </summary>
	/// <param name="progress">The progress towards the threshold, from 0 to 1.</param>
	/// <param name="distance">The distance pulled, in device independent units.</param>
	void OnPullChanged(double progress, double distance);

	/// <summary>
	/// Called when the phase changes.
	/// </summary>
	/// <param name="previous">The previous phase.</param>
	/// <param name="current">The new phase.</param>
	void OnStateChanged(PullState previous, PullState current);
}
