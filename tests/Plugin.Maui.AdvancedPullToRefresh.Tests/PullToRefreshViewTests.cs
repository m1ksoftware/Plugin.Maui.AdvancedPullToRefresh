// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

using Microsoft.Maui.Controls;

namespace Plugin.Maui.AdvancedPullToRefresh.Tests;

/// <summary>
/// Tests of <see cref="PullToRefreshView"/> without a platform: what a custom indicator receives (bindings and
/// callbacks), the events and the command of a pull.
/// </summary>
[Collection(ApplicationCollection.Name)]
public class PullToRefreshViewTests
{
	/// <summary>
	/// The indicator of the template gets the context and the callbacks of every movement and phase.
	/// </summary>
	[Fact]
	public void CustomIndicator_GetsContextAndCallbacks()
	{
		var view = new PullToRefreshView { IndicatorTemplate = new DataTemplate(() => new RecordingIndicator()) };
		RecordingIndicator indicator = FindIndicator(view);

		view.Tracker.TryBeginPull();
		view.Tracker.Pull(40);
		view.Tracker.Pull(90);

		var context = Assert.IsType<PullIndicatorContext>(indicator.BindingContext);
		Assert.Equal(PullState.Armed, context.State);
		Assert.True(context.IsArmed);
		Assert.True(context.IsPulling);
		Assert.Equal(1, context.Progress);
		Assert.Equal(90, context.Distance);
		Assert.Equal(["Idle>Pulling", "Pulling>Armed"], indicator.States);
		Assert.Equal([0.0, 0.5, 1.0], indicator.Progresses);
	}

	/// <summary>
	/// The release past the threshold sets <see cref="PullToRefreshView.IsRefreshing"/>, raises the events and runs the
	/// command with its parameter.
	/// </summary>
	[Fact]
	public void Release_RunsTheCommand()
	{
		object? parameter = null;
		var view = new PullToRefreshView { Command = new Command<object>(p => parameter = p), CommandParameter = "list" };
		var states = new List<PullState>();
		int refreshing = 0;
		view.StateChanged += (_, e) => states.Add(e.Current);
		view.Refreshing += (_, _) => refreshing++;

		view.Tracker.TryBeginPull();
		view.Tracker.Pull(100);
		view.Tracker.Release();

		Assert.True(view.IsRefreshing);
		Assert.Equal(PullState.Refreshing, view.State);
		Assert.Equal("list", parameter);
		Assert.Equal(1, refreshing);
		Assert.Equal([PullState.Pulling, PullState.Armed, PullState.Refreshing], states);
	}

	/// <summary>
	/// Without a command that can run or a subscriber, the refresh ends at once (without a platform the indicator goes
	/// away at once too).
	/// </summary>
	[Fact]
	public void ReleaseWithoutCommand_EndsAtOnce()
	{
		var view = new PullToRefreshView { MinimumRefreshTime = TimeSpan.Zero, Command = new Command(() => { }, () => false) };

		view.Tracker.TryBeginPull();
		view.Tracker.Pull(100);
		view.Tracker.Release();

		Assert.False(view.IsRefreshing);
		Assert.Equal(PullState.Idle, view.State);
	}

	/// <summary>
	/// Setting <see cref="PullToRefreshView.IsRefreshing"/> from code shows the indicator without running the command,
	/// even when the pull is disabled; back to <see langword="false"/>, the indicator goes away.
	/// </summary>
	[Fact]
	public void IsRefreshingFromCode_ShowsIndicatorWithoutCommand()
	{
		int executed = 0;
		var view = new PullToRefreshView { MinimumRefreshTime = TimeSpan.Zero, IsPullEnabled = false, Command = new Command(() => executed++) };
		var states = new List<PullState>();
		view.StateChanged += (_, e) => states.Add(e.Current);

		view.IsRefreshing = true;
		Assert.Equal(PullState.Refreshing, view.State);
		Assert.Equal(0, executed);
		Assert.False(view.Tracker.TryBeginPull());

		view.IsRefreshing = false;
		Assert.Equal(PullState.Idle, view.State);
		Assert.Equal([PullState.Refreshing, PullState.Completing, PullState.Idle], states);
	}

	/// <summary>
	/// <see cref="PullToRefreshView.IsRefreshing"/> set from code during a pull: a cancelled pull shows the refresh
	/// right after, without running the command.
	/// </summary>
	[Fact]
	public void IsRefreshingDuringPull_ShownAfterTheGesture()
	{
		int executed = 0;
		var view = new PullToRefreshView { Command = new Command(() => executed++) };

		view.Tracker.TryBeginPull();
		view.Tracker.Pull(20);
		view.IsRefreshing = true;
		Assert.Equal(PullState.Pulling, view.State);

		view.Tracker.Release();
		Assert.Equal(PullState.Refreshing, view.State);
		Assert.Equal(0, executed);
	}

	/// <summary>
	/// Without <see cref="PullToRefreshView.Threshold"/> the threshold is the height of the indicator; set, it wins.
	/// </summary>
	[Fact]
	public void Threshold_DefaultsToIndicatorHeight()
	{
		var view = new PullToRefreshView { IndicatorHeight = 112 };
		view.Tracker.TryBeginPull();

		view.Tracker.Pull(100);
		Assert.Equal(PullState.Pulling, view.State);
		view.Tracker.Pull(112);
		Assert.Equal(PullState.Armed, view.State);

		view.Tracker.Pull(0);
		view.Threshold = 60;
		view.Tracker.Pull(60);
		Assert.Equal(PullState.Armed, view.State);
		Assert.Equal(60, view.Tracker.Threshold);
	}

	/// <summary>
	/// <see cref="PullToRefreshView.CompletionHoldTime"/> keeps the phase <see cref="PullState.Completing"/> before the
	/// indicator goes away.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task CompletionHoldTime_KeepsTheResultVisible()
	{
		var view = new PullToRefreshView { MinimumRefreshTime = TimeSpan.Zero, CompletionHoldTime = TimeSpan.FromMilliseconds(150) };

		view.IsRefreshing = true;
		view.IsRefreshing = false;
		Assert.Equal(PullState.Completing, view.State);

		await Task.Delay(50, TestContext.Current.CancellationToken);
		Assert.Equal(PullState.Completing, view.State);

		await WaitForAsync(() => view.State == PullState.Idle);
	}

	/// <summary>
	/// The screen reader hears the start and the end of a refresh, with the texts of the app; empty texts say nothing.
	/// </summary>
	[Fact]
	public void Announcements_AtStartAndEnd()
	{
		var spoken = new List<string>();
		var view = new PullToRefreshView { MinimumRefreshTime = TimeSpan.Zero, RefreshingAnnouncement = "Loading the feed", Announcer = spoken.Add };

		view.IsRefreshing = true;
		view.IsRefreshing = false;
		Assert.Equal(["Loading the feed", "Refresh complete"], spoken);

		view.RefreshingAnnouncement = string.Empty;
		view.RefreshedAnnouncement = null;
		view.IsRefreshing = true;
		view.IsRefreshing = false;
		Assert.Equal(2, spoken.Count);
	}

	/// <summary>
	/// Push mode: the indicator slides in a band as tall as itself; overlay: it comes down over the content, beyond its
	/// height too.
	/// </summary>
	[Fact]
	public void Layout_PushAndOverlay()
	{
		var view = new PullToRefreshView { IndicatorHeight = 80, IndicatorOffset = 40 };
		ContentView host = GetIndicatorHost(view);
		var clip = (Grid)host.Parent;

		view.OnPlatformGap(30);
		Assert.Equal(-50, host.TranslationY);
		view.OnPlatformGap(120);
		Assert.Equal(0, host.TranslationY);
		Assert.Equal(80, clip.HeightRequest);
		Assert.Equal(40, clip.TranslationY);
		Assert.True(clip.IsVisible);

		view.Mode = PullMode.Overlay;
		Assert.Equal(40, host.TranslationY);
		Assert.Equal(LayoutOptions.Fill, clip.VerticalOptions);

		view.OnPlatformGap(0);
		Assert.False(clip.IsVisible);
	}

	/// <summary>
	/// Pinned: the indicator stays still and only the part above the content is visible (a clip, not a new layout).
	/// </summary>
	[Fact]
	public void Layout_Pinned()
	{
		var view = new PullToRefreshView { IndicatorHeight = 100, IndicatorMotion = IndicatorMotion.Pinned };
		ContentView host = GetIndicatorHost(view);
		var clip = (Grid)host.Parent;

		view.OnPlatformGap(30);
		Assert.Equal(0, host.TranslationY);
		var geometry = Assert.IsType<Microsoft.Maui.Controls.Shapes.RectangleGeometry>(clip.Clip);
		Assert.Equal(30, geometry.Rect.Height);

		view.OnPlatformGap(140);
		Assert.Equal(100, geometry.Rect.Height);

		view.IndicatorMotion = IndicatorMotion.Slide;
		Assert.Null(clip.Clip);
		Assert.Equal(0, host.TranslationY);
	}

	/// <summary>
	/// Disabling the pull stops new pulls.
	/// </summary>
	[Fact]
	public void PullDisabled_NoPull()
	{
		var view = new PullToRefreshView { IsPullEnabled = false };
		Assert.False(view.Tracker.TryBeginPull());
		Assert.Equal(PullState.Idle, view.State);
	}

	/// <summary>
	/// Without a template the indicator is a <see cref="RefreshRing"/> bound to the progress and the refresh.
	/// </summary>
	[Fact]
	public void DefaultIndicator_IsARing()
	{
		var view = new PullToRefreshView();
		var ring = Assert.IsType<RefreshRing>(GetIndicatorHost(view).Content);

		view.Tracker.TryBeginPull();
		view.Tracker.Pull(40);

		Assert.Equal(0.5, ring.Progress);
		Assert.False(ring.IsSpinning);
	}

	/// <summary>
	/// The default ring follows a whole refresh: it fills while pulling, spins while refreshing and goes back to empty
	/// at the end.
	/// </summary>
	[Fact]
	public void DefaultIndicator_FollowsTheWholeRefresh()
	{
		var view = new PullToRefreshView { MinimumRefreshTime = TimeSpan.Zero, Command = new Command(() => { }) };
		var ring = Assert.IsType<RefreshRing>(GetIndicatorHost(view).Content);

		view.Tracker.TryBeginPull();
		view.Tracker.Pull(100);
		Assert.Equal(1, ring.Progress);
		Assert.False(ring.IsSpinning);

		view.Tracker.Release();
		Assert.Equal(PullState.Refreshing, view.State);
		Assert.True(ring.IsSpinning);

		view.IsRefreshing = false;
		Assert.Equal(PullState.Idle, view.State);
		Assert.False(ring.IsSpinning);
		Assert.Equal(0, ring.Progress);
	}

	/// <summary>
	/// The default ring takes the implicit style of the app (e.g. colors for the dark theme), as the rings of the
	/// templates do; without a style it keeps the defaults of <see cref="RefreshRing"/>.
	/// </summary>
	[Fact]
	public void DefaultIndicator_TakesTheStyleOfTheApp()
	{
		Application? previous = Application.Current;

		try
		{
			// As in an app: the control in a page of a window of the application, which provides the styles
			var app = new Application();
			Application.Current = app;
			var plain = new PullToRefreshView();
			_ = new Window(new ContentPage { Content = plain }) { Parent = app };
			Assert.Equal(Color.FromArgb("#5F6368"), Assert.IsType<RefreshRing>(GetIndicatorHost(plain).Content).Color);

			var style = new Style(typeof(RefreshRing));
			style.Setters.Add(new Setter { Property = RefreshRing.ColorProperty, Value = Colors.Red });
			style.Setters.Add(new Setter { Property = RefreshRing.TrackColorProperty, Value = Colors.Navy });
			app.Resources.Add(style);
			var styled = new PullToRefreshView();
			_ = new Window(new ContentPage { Content = styled }) { Parent = app };
			var ring = Assert.IsType<RefreshRing>(GetIndicatorHost(styled).Content);

			Assert.Equal(Colors.Red, ring.Color);
			Assert.Equal(Colors.Navy, ring.TrackColor);
		}
		finally
		{
			Application.Current = previous;
		}
	}

	/// <summary>
	/// Waits for a condition, at most two seconds.
	/// </summary>
	/// <param name="condition">The condition.</param>
	/// <returns>A task that completes when the condition is true.</returns>
	private static async Task WaitForAsync(Func<bool> condition)
	{
		for (int i = 0; i < 100 && !condition(); i++)
		{
			await Task.Delay(20, TestContext.Current.CancellationToken);
		}

		Assert.True(condition());
	}

	/// <summary>
	/// Gets the host of the indicator, inside the control.
	/// </summary>
	/// <param name="view">The control.</param>
	/// <returns>The host.</returns>
	private static ContentView GetIndicatorHost(PullToRefreshView view)
		=> (ContentView)typeof(PullToRefreshView).GetField("indicatorHost", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(view)!;

	/// <summary>
	/// Gets the indicator created from the template.
	/// </summary>
	/// <param name="view">The control.</param>
	/// <returns>The indicator.</returns>
	private static RecordingIndicator FindIndicator(PullToRefreshView view) => Assert.IsType<RecordingIndicator>(GetIndicatorHost(view).Content);

	/// <summary>
	/// An indicator that records the callbacks.
	/// </summary>
	private sealed class RecordingIndicator : ContentView, IPullToRefreshIndicator
	{
		/// <summary>
		/// Gets the phases received, as "previous>current".
		/// </summary>
		public List<string> States { get; } = [];

		/// <summary>
		/// Gets the progresses received.
		/// </summary>
		public List<double> Progresses { get; } = [];

		/// <inheritdoc/>
		public void OnPullChanged(double progress, double distance) => this.Progresses.Add(progress);

		/// <inheritdoc/>
		public void OnStateChanged(PullState previous, PullState current) => this.States.Add($"{previous}>{current}");
	}
}
