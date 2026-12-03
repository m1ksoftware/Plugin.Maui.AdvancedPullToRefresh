// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using AdvancedPullToRefresh.Showcase.Models;

namespace AdvancedPullToRefresh.Showcase.ViewModels;

/// <summary>
/// A feed of messages with a simulated download: the binding context of the demos.
/// </summary>
public sealed class FeedViewModel : INotifyPropertyChanged
{
	/// <summary>
	/// The authors of the messages.
	/// </summary>
	private static readonly string[] Authors = ["Ava Martin", "Leo Rossi", "Mia Chen", "Noah Weber", "Sara Costa", "Liam Novak", "Emma Dubois", "Omar Haddad", "Yuki Tanaka", "Lucas Silva"];

	/// <summary>
	/// The texts of the messages.
	/// </summary>
	private static readonly string[] Messages =
	[
		"The new build is ready for testing on both platforms.",
		"Can we move the review to tomorrow morning?",
		"I pushed the fix for the scrolling issue on tablets.",
		"Lunch at the usual place? I booked for 1 pm.",
		"The designs for the onboarding are in the shared folder.",
		"Release notes drafted, have a look when you can.",
		"Thanks for the help with the release yesterday!",
		"Customer feedback is great so far, see the summary.",
		"Reminder: the demo starts at 4 pm in room B.",
		"Updated the roadmap with the dates we agreed.",
	];

	/// <summary>
	/// The colors of the avatars.
	/// </summary>
	private static readonly Color[] Palette =
	[
		Color.FromArgb("#5B5BF7"), Color.FromArgb("#F2476A"), Color.FromArgb("#22A06B"), Color.FromArgb("#FF8A5B"),
		Color.FromArgb("#1E9BD7"), Color.FromArgb("#8E5BE8"), Color.FromArgb("#D9A400"),
	];

	/// <summary>
	/// The source of the fake content.
	/// </summary>
	private readonly Random random = new(11);

	/// <summary>
	/// Whether a refresh is running.
	/// </summary>
	private bool isRefreshing;

	/// <summary>
	/// When the feed was updated last.
	/// </summary>
	private DateTime? lastUpdated;

	/// <summary>
	/// Initializes a new instance of the <see cref="FeedViewModel"/> class.
	/// </summary>
	/// <param name="initialCount">How many messages the feed starts with.</param>
	public FeedViewModel(int initialCount = 14)
	{
		for (int i = 0; i < initialCount; i++)
		{
			Items.Add(this.CreateItem(i < 3 ? $"{(i + 1) * 7}m" : $"{i - 1}h"));
		}

		Items.CollectionChanged += (_, _) => this.OnPropertyChanged(nameof(HasItems));
		RefreshCommand = new Command(async () => await this.RefreshAsync());
		RefreshFromCodeCommand = new Command(async () => await this.RefreshFromCodeAsync());
	}

	/// <inheritdoc/>
	public event PropertyChangedEventHandler? PropertyChanged;

	/// <summary>
	/// Gets the messages, the newest first.
	/// </summary>
	public ObservableCollection<FeedItem> Items { get; } = [];

	/// <summary>
	/// Gets a value indicating whether the feed has messages.
	/// </summary>
	public bool HasItems => Items.Count > 0;

	/// <summary>
	/// Gets or sets a value indicating whether a refresh is running (bound two-way to the control).
	/// </summary>
	public bool IsRefreshing
	{
		get => this.isRefreshing;
		set => this.Set(ref this.isRefreshing, value);
	}

	/// <summary>
	/// Gets or sets how long the simulated download lasts.
	/// </summary>
	public TimeSpan RefreshDuration { get; set; } = TimeSpan.FromSeconds(1.5);

	/// <summary>
	/// Gets the time of the last update, as shown under the indicator.
	/// </summary>
	public string LastUpdatedText => this.lastUpdated is DateTime last ? $"Last update {last:HH:mm:ss}" : "Never updated";

	/// <summary>
	/// Gets the command of the pull: the control has already set <see cref="IsRefreshing"/>.
	/// </summary>
	public ICommand RefreshCommand { get; }

	/// <summary>
	/// Gets the command of a refresh button: it sets <see cref="IsRefreshing"/> itself, and the control shows the
	/// indicator.
	/// </summary>
	public ICommand RefreshFromCodeCommand { get; }

	/// <summary>
	/// Runs a refresh started from code: <see cref="IsRefreshing"/> shows the indicator, without the command of the
	/// pull.
	/// </summary>
	/// <returns>A task that completes with the refresh.</returns>
	public async Task RefreshFromCodeAsync()
	{
		if (IsRefreshing)
		{
			return;
		}

		IsRefreshing = true;
		await this.DownloadAsync();
		IsRefreshing = false;
	}

	/// <summary>
	/// Removes all the messages.
	/// </summary>
	public void Clear() => Items.Clear();

	/// <summary>
	/// Adds some messages.
	/// </summary>
	public void Fill()
	{
		for (int i = 0; i < 10; i++)
		{
			Items.Add(this.CreateItem($"{i + 1}h"));
		}
	}

	/// <summary>
	/// Runs the refresh requested by a pull.
	/// </summary>
	/// <returns>A task that completes with the refresh.</returns>
	private async Task RefreshAsync()
	{
		await this.DownloadAsync();
		IsRefreshing = false;
	}

	/// <summary>
	/// Simulates a download: after <see cref="RefreshDuration"/>, one to three new messages on top (ten for an empty
	/// feed: its first load).
	/// </summary>
	/// <returns>A task that completes with the download.</returns>
	private async Task DownloadAsync()
	{
		await Task.Delay(RefreshDuration);

		foreach (FeedItem item in Items)
		{
			item.IsNew = false;
		}

		int count = Items.Count == 0 ? 10 : this.random.Next(1, 4);

		for (int i = 0; i < count; i++)
		{
			Items.Insert(0, this.CreateItem("now", isNew: true));
		}

		this.lastUpdated = DateTime.Now;
		this.OnPropertyChanged(nameof(LastUpdatedText));
	}

	/// <summary>
	/// Creates a message.
	/// </summary>
	/// <param name="time">When it arrived, as shown.</param>
	/// <param name="isNew">Whether it arrived with this refresh.</param>
	/// <returns>The message.</returns>
	private FeedItem CreateItem(string time, bool isNew = false)
		=> new(Authors[this.random.Next(Authors.Length)], Messages[this.random.Next(Messages.Length)], time, Palette[this.random.Next(Palette.Length)]) { IsNew = isNew };

	/// <summary>
	/// Sets a field and notifies the change.
	/// </summary>
	/// <typeparam name="T">The type of the field.</typeparam>
	/// <param name="field">The field.</param>
	/// <param name="value">The new value.</param>
	/// <param name="name">The name of the property.</param>
	private void Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
	{
		if (!EqualityComparer<T>.Default.Equals(field, value))
		{
			field = value;
			this.OnPropertyChanged(name);
		}
	}

	/// <summary>
	/// Raises <see cref="PropertyChanged"/>.
	/// </summary>
	/// <param name="name">The name of the property.</param>
	private void OnPropertyChanged(string? name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
