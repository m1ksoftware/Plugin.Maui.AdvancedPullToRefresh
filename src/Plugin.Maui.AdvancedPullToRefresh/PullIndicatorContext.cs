// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Plugin.Maui.AdvancedPullToRefresh;

/// <summary>
/// The binding context of the indicator (<see cref="PullToRefreshView.IndicatorTemplate"/>): the phase and the progress
/// of the pull. The indicator decides what to show for each of them: a ring that fills, an arrow that turns, a logo that
/// starts moving when the refresh begins…
/// </summary>
public sealed class PullIndicatorContext : INotifyPropertyChanged
{
	/// <summary>
	/// The current phase.
	/// </summary>
	private PullState state;

	/// <summary>
	/// The progress towards the threshold.
	/// </summary>
	private double progress;

	/// <summary>
	/// The distance pulled.
	/// </summary>
	private double distance;

	/// <inheritdoc/>
	public event PropertyChangedEventHandler? PropertyChanged;

	/// <summary>
	/// Gets the current phase.
	/// </summary>
	public PullState State
	{
		get => this.state;
		internal set
		{
			if (this.Set(ref this.state, value))
			{
				this.OnPropertyChanged(nameof(IsPulling));
				this.OnPropertyChanged(nameof(IsArmed));
				this.OnPropertyChanged(nameof(IsRefreshing));
				this.OnPropertyChanged(nameof(IsCompleting));
			}
		}
	}

	/// <summary>
	/// Gets the progress towards the threshold, from 0 to 1 (1 while refreshing).
	/// </summary>
	public double Progress
	{
		get => this.progress;
		internal set => this.Set(ref this.progress, value);
	}

	/// <summary>
	/// Gets the distance pulled, in device independent units (beyond the threshold too).
	/// </summary>
	public double Distance
	{
		get => this.distance;
		internal set => this.Set(ref this.distance, value);
	}

	/// <summary>
	/// Gets a value indicating whether the finger is pulling (before or past the threshold).
	/// </summary>
	public bool IsPulling => State is PullState.Pulling or PullState.Armed;

	/// <summary>
	/// Gets a value indicating whether the pull is past the threshold: releasing now starts the refresh.
	/// </summary>
	public bool IsArmed => State == PullState.Armed;

	/// <summary>
	/// Gets a value indicating whether the refresh is running, until the indicator is hidden.
	/// </summary>
	public bool IsRefreshing => State is PullState.Refreshing or PullState.Completing;

	/// <summary>
	/// Gets a value indicating whether the refresh has ended and the indicator is going away.
	/// </summary>
	public bool IsCompleting => State == PullState.Completing;

	/// <summary>
	/// Sets a field and raises <see cref="PropertyChanged"/> if it changed.
	/// </summary>
	/// <typeparam name="T">The type of the field.</typeparam>
	/// <param name="field">The field.</param>
	/// <param name="value">The new value.</param>
	/// <param name="name">The name of the property.</param>
	/// <returns><see langword="true"/> if the value changed.</returns>
	private bool Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
	{
		if (EqualityComparer<T>.Default.Equals(field, value))
		{
			return false;
		}

		field = value;
		this.OnPropertyChanged(name);
		return true;
	}

	/// <summary>
	/// Raises <see cref="PropertyChanged"/>.
	/// </summary>
	/// <param name="name">The name of the property.</param>
	private void OnPropertyChanged(string? name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
