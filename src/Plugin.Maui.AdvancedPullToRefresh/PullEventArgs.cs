// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

namespace Plugin.Maui.AdvancedPullToRefresh;

/// <summary>
/// Provides data for the <see cref="PullToRefreshView.StateChanged"/> event.
/// </summary>
/// <param name="previous">The previous phase.</param>
/// <param name="current">The new phase.</param>
public sealed class PullStateChangedEventArgs(PullState previous, PullState current) : EventArgs
{
	/// <summary>
	/// Gets the previous phase.
	/// </summary>
	public PullState Previous { get; } = previous;

	/// <summary>
	/// Gets the new phase.
	/// </summary>
	public PullState Current { get; } = current;
}

/// <summary>
/// Provides data for the <see cref="PullToRefreshView.PullChanged"/> event.
/// </summary>
/// <param name="progress">The progress towards the threshold, from 0 to 1.</param>
/// <param name="distance">The distance pulled, in device independent units.</param>
public sealed class PullChangedEventArgs(double progress, double distance) : EventArgs
{
	/// <summary>
	/// Gets the progress towards the threshold, from 0 to 1.
	/// </summary>
	public double Progress { get; } = progress;

	/// <summary>
	/// Gets the distance pulled, in device independent units.
	/// </summary>
	public double Distance { get; } = distance;
}
