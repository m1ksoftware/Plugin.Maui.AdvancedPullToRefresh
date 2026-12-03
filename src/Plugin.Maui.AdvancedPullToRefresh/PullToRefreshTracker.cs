// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

namespace Plugin.Maui.AdvancedPullToRefresh;

/// <summary>
/// The logic of a pull-to-refresh, independent of the platform: it follows the distance pulled, decides when the
/// release starts a refresh and keeps the refresh visible for a minimum time.
/// </summary>
/// <remarks>
/// The platform code reports the gesture (<see cref="TryBeginPull"/>, <see cref="Pull"/>, <see cref="Release"/>);
/// a refresh can also start without a gesture (<see cref="BeginRefresh"/>). The control reports the end of the
/// refresh (<see cref="GetRemainingRefreshTime"/>, <see cref="Complete"/>) and the end of the animation that hides the
/// indicator (<see cref="Reset"/>).
/// </remarks>
public sealed class PullToRefreshTracker
{
	/// <summary>
	/// The default distance, in device independent units, to pull before the release starts a refresh.
	/// </summary>
	public const double DefaultThreshold = 80;

	/// <summary>
	/// The default minimum time the refresh stays visible: a very fast refresh would only flash the indicator.
	/// </summary>
	public static readonly TimeSpan DefaultMinimumRefreshTime = TimeSpan.FromMilliseconds(600);

	/// <summary>
	/// The clock.
	/// </summary>
	private readonly TimeProvider timeProvider;

	/// <summary>
	/// When the current refresh started.
	/// </summary>
	private long refreshStarted;

	/// <summary>
	/// Initializes a new instance of the <see cref="PullToRefreshTracker"/> class.
	/// </summary>
	/// <param name="timeProvider">The clock; the system clock when <see langword="null"/>.</param>
	public PullToRefreshTracker(TimeProvider? timeProvider = null)
	{
		this.timeProvider = timeProvider ?? TimeProvider.System;
	}

	/// <summary>
	/// Raised when <see cref="State"/> or <see cref="Distance"/> change.
	/// </summary>
	public event EventHandler? Changed;

	/// <summary>
	/// Raised when the pull passes the threshold (the moment for a haptic feedback).
	/// </summary>
	public event EventHandler? Armed;

	/// <summary>
	/// Raised when a release starts a refresh.
	/// </summary>
	public event EventHandler? RefreshRequested;

	/// <summary>
	/// Gets or sets the distance to pull before the release starts a refresh.
	/// </summary>
	public double Threshold { get; set; } = DefaultThreshold;

	/// <summary>
	/// Gets or sets the minimum time the refresh stays visible.
	/// </summary>
	public TimeSpan MinimumRefreshTime { get; set; } = DefaultMinimumRefreshTime;

	/// <summary>
	/// Gets or sets a value indicating whether a new pull can start (e.g. only when the list has items).
	/// </summary>
	public bool IsEnabled { get; set; } = true;

	/// <summary>
	/// Gets the current phase.
	/// </summary>
	public PullState State { get; private set; }

	/// <summary>
	/// Gets the distance pulled, in device independent units.
	/// </summary>
	public double Distance { get; private set; }

	/// <summary>
	/// Gets how far the pull is from the threshold, from 0 to 1 (1 when armed or refreshing).
	/// </summary>
	public double Progress => State is PullState.Refreshing or PullState.Completing
		? 1
		: Threshold > 0 ? Math.Clamp(Distance / Threshold, 0, 1) : 0;

	/// <summary>
	/// Starts a pull, if enabled and nothing else is in progress.
	/// </summary>
	/// <returns><see langword="true"/> if the pull started: the platform then follows the gesture.</returns>
	public bool TryBeginPull()
	{
		if (!IsEnabled || State != PullState.Idle)
		{
			return false;
		}

		this.SetState(PullState.Pulling, 0);
		return true;
	}

	/// <summary>
	/// Follows the gesture: the new distance pulled.
	/// </summary>
	/// <param name="distance">The distance, in device independent units (negative values count as 0).</param>
	public void Pull(double distance)
	{
		if (State is not (PullState.Pulling or PullState.Armed))
		{
			return;
		}

		distance = Math.Max(0, distance);
		bool armed = Threshold > 0 && distance >= Threshold;
		bool becameArmed = armed && State == PullState.Pulling;
		this.SetState(armed ? PullState.Armed : PullState.Pulling, distance);

		if (becameArmed)
		{
			Armed?.Invoke(this, EventArgs.Empty);
		}
	}

	/// <summary>
	/// Ends the gesture: past the threshold the refresh starts, otherwise the pull is cancelled.
	/// </summary>
	/// <returns><see langword="true"/> if the refresh started: the platform keeps the content down.</returns>
	public bool Release()
	{
		if (State == PullState.Armed)
		{
			this.refreshStarted = this.timeProvider.GetTimestamp();
			this.SetState(PullState.Refreshing, Distance);
			RefreshRequested?.Invoke(this, EventArgs.Empty);
			return true;
		}

		if (State == PullState.Pulling)
		{
			this.SetState(PullState.Idle, 0);
		}

		return false;
	}

	/// <summary>
	/// Starts a refresh without a pull: from code, or from a user action other than the gesture.
	/// </summary>
	/// <param name="requestRefresh">
	/// Whether to raise <see cref="RefreshRequested"/>: <see langword="true"/> when the user asked for the refresh and
	/// someone has to do it, <see langword="false"/> when the code that starts it is already doing the work.
	/// </param>
	/// <returns><see langword="true"/> if the refresh started (nothing else was in progress).</returns>
	public bool BeginRefresh(bool requestRefresh = false)
	{
		if (State != PullState.Idle)
		{
			return false;
		}

		this.refreshStarted = this.timeProvider.GetTimestamp();
		this.SetState(PullState.Refreshing, 0);

		if (requestRefresh)
		{
			RefreshRequested?.Invoke(this, EventArgs.Empty);
		}

		return true;
	}

	/// <summary>
	/// Returns how long the refresh must still stay visible, so that it lasts at least
	/// <see cref="MinimumRefreshTime"/>.
	/// </summary>
	/// <returns>The time to wait before <see cref="Complete"/>; zero when not refreshing.</returns>
	public TimeSpan GetRemainingRefreshTime()
	{
		if (State != PullState.Refreshing)
		{
			return TimeSpan.Zero;
		}

		TimeSpan remaining = MinimumRefreshTime - this.timeProvider.GetElapsedTime(this.refreshStarted);
		return remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero;
	}

	/// <summary>
	/// Ends the refresh: the platform then hides the indicator and calls <see cref="Reset"/>.
	/// </summary>
	/// <returns><see langword="true"/> if a refresh was running.</returns>
	public bool Complete()
	{
		if (State != PullState.Refreshing)
		{
			return false;
		}

		this.SetState(PullState.Completing, Distance);
		return true;
	}

	/// <summary>
	/// Goes back to <see cref="PullState.Idle"/>, after the indicator has been hidden.
	/// </summary>
	public void Reset() => this.SetState(PullState.Idle, 0);

	/// <summary>
	/// Changes phase and distance and raises <see cref="Changed"/> if something changed.
	/// </summary>
	/// <param name="state">The new phase.</param>
	/// <param name="distance">The new distance.</param>
	private void SetState(PullState state, double distance)
	{
		if (state == State && distance == Distance)
		{
			return;
		}

		State = state;
		Distance = distance;
		Changed?.Invoke(this, EventArgs.Empty);
	}
}
