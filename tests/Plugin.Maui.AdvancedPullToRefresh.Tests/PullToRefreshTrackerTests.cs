// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

namespace Plugin.Maui.AdvancedPullToRefresh.Tests;

/// <summary>
/// Tests of <see cref="PullToRefreshTracker"/>: the phases of a pull, the threshold, the release and the minimum time
/// of the refresh.
/// </summary>
public class PullToRefreshTrackerTests
{
	/// <summary>
	/// The clock of the tests.
	/// </summary>
	private readonly ManualClock clock = new();

	/// <summary>
	/// A pull below the threshold is cancelled by the release; the progress follows the distance.
	/// </summary>
	[Fact]
	public void ReleaseBeforeThreshold_Cancels()
	{
		var tracker = this.Create();

		Assert.True(tracker.TryBeginPull());
		tracker.Pull(40);

		Assert.Equal(PullState.Pulling, tracker.State);
		Assert.Equal(0.5, tracker.Progress);
		Assert.False(tracker.Release());
		Assert.Equal(PullState.Idle, tracker.State);
		Assert.Equal(0, tracker.Distance);
	}

	/// <summary>
	/// Past the threshold the pull is armed once (the haptic feedback), and back below it is not armed any more.
	/// </summary>
	[Fact]
	public void Threshold_ArmsOncePerCrossing()
	{
		var tracker = this.Create();
		int armed = 0;
		tracker.Armed += (_, _) => armed++;
		tracker.TryBeginPull();

		tracker.Pull(85);
		tracker.Pull(95);
		Assert.Equal(PullState.Armed, tracker.State);
		Assert.Equal(1, tracker.Progress);
		Assert.Equal(1, armed);

		tracker.Pull(60);
		Assert.Equal(PullState.Pulling, tracker.State);
		tracker.Pull(90);
		Assert.Equal(2, armed);
	}

	/// <summary>
	/// The release past the threshold starts the refresh once; a new pull cannot start during it.
	/// </summary>
	[Fact]
	public void ReleaseWhenArmed_StartsRefresh()
	{
		var tracker = this.Create();
		int requested = 0;
		tracker.RefreshRequested += (_, _) => requested++;
		tracker.TryBeginPull();
		tracker.Pull(100);

		Assert.True(tracker.Release());
		Assert.Equal(PullState.Refreshing, tracker.State);
		Assert.Equal(1, requested);
		Assert.Equal(1, tracker.Progress);
		Assert.False(tracker.TryBeginPull());
		Assert.False(tracker.Release());
		Assert.Equal(1, requested);
	}

	/// <summary>
	/// A refresh shorter than the minimum time waits for the rest; then it completes and goes back to idle.
	/// </summary>
	[Fact]
	public void Refresh_LastsAtLeastTheMinimumTime()
	{
		var tracker = this.Create();
		tracker.TryBeginPull();
		tracker.Pull(100);
		tracker.Release();

		this.clock.Advance(TimeSpan.FromMilliseconds(200));
		Assert.Equal(TimeSpan.FromMilliseconds(400), tracker.GetRemainingRefreshTime());

		this.clock.Advance(TimeSpan.FromSeconds(1));
		Assert.Equal(TimeSpan.Zero, tracker.GetRemainingRefreshTime());

		Assert.True(tracker.Complete());
		Assert.Equal(PullState.Completing, tracker.State);
		Assert.False(tracker.Complete());

		tracker.Reset();
		Assert.Equal(PullState.Idle, tracker.State);
		Assert.True(tracker.TryBeginPull());
	}

	/// <summary>
	/// Disabled (e.g. an empty list), no pull starts; the movements outside a pull are ignored.
	/// </summary>
	[Fact]
	public void Disabled_NoPull()
	{
		var tracker = this.Create();
		tracker.IsEnabled = false;

		Assert.False(tracker.TryBeginPull());
		tracker.Pull(120);
		Assert.Equal(PullState.Idle, tracker.State);
		Assert.Equal(0, tracker.Distance);
	}

	/// <summary>
	/// <see cref="PullToRefreshTracker.Changed"/> is raised only when something changes; negative distances count as 0.
	/// </summary>
	[Fact]
	public void Changed_OnlyOnChanges()
	{
		var tracker = this.Create();
		int changes = 0;
		tracker.Changed += (_, _) => changes++;

		tracker.TryBeginPull();
		tracker.Pull(-10);
		tracker.Pull(0);
		tracker.Pull(30);
		tracker.Pull(30);

		Assert.Equal(2, changes);
	}

	/// <summary>
	/// A refresh started without a pull: from code it does not request the work, from a command of the user it does; it
	/// cannot start while something else is in progress, and it lasts the minimum time too.
	/// </summary>
	[Fact]
	public void BeginRefresh_WithoutPull()
	{
		var tracker = this.Create();
		int requested = 0;
		tracker.RefreshRequested += (_, _) => requested++;

		Assert.True(tracker.BeginRefresh());
		Assert.Equal(PullState.Refreshing, tracker.State);
		Assert.Equal(1, tracker.Progress);
		Assert.Equal(0, requested);
		Assert.False(tracker.BeginRefresh(requestRefresh: true));
		Assert.Equal(TimeSpan.FromMilliseconds(600), tracker.GetRemainingRefreshTime());

		tracker.Complete();
		tracker.Reset();
		Assert.True(tracker.BeginRefresh(requestRefresh: true));
		Assert.Equal(1, requested);

		tracker.Complete();
		tracker.Reset();
		tracker.TryBeginPull();
		Assert.False(tracker.BeginRefresh());
		Assert.Equal(PullState.Pulling, tracker.State);
	}

	/// <summary>
	/// Creates a tracker with the default threshold (80) and minimum time (600 ms) on the clock of the tests.
	/// </summary>
	/// <returns>The tracker.</returns>
	private PullToRefreshTracker Create() => new(this.clock);

	/// <summary>
	/// A clock moved by the tests.
	/// </summary>
	private sealed class ManualClock : TimeProvider
	{
		/// <summary>
		/// The current timestamp, in ticks.
		/// </summary>
		private long now;

		/// <inheritdoc/>
		public override long TimestampFrequency => TimeSpan.TicksPerSecond;

		/// <inheritdoc/>
		public override long GetTimestamp() => this.now;

		/// <summary>
		/// Moves the clock forward.
		/// </summary>
		/// <param name="time">How much.</param>
		public void Advance(TimeSpan time) => this.now += time.Ticks;
	}
}
