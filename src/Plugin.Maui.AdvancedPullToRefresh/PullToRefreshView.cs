// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

using System.Windows.Input;
using Microsoft.Maui.Controls.Shapes;

namespace Plugin.Maui.AdvancedPullToRefresh;

/// <summary>
/// Pull-to-refresh around a <see cref="CollectionView"/>, with an indicator of your own: the control handles the
/// gesture, the phases and the command; the indicator (<see cref="IndicatorTemplate"/>) shows them as it likes, through
/// the bindings of <see cref="PullIndicatorContext"/> or the callbacks of <see cref="IPullToRefreshIndicator"/>.
/// </summary>
/// <remarks>
/// <para>
/// The content must be a <see cref="CollectionView"/>. The gesture is native: on iOS the bounce of the list beyond its
/// top, on Android the touches on the list when it is at its top (the stretch effect of the list is turned off).
/// </para>
/// <para>
/// The release past <see cref="Threshold"/> sets <see cref="IsRefreshing"/> and runs <see cref="Command"/>; the refresh
/// ends when <see cref="IsRefreshing"/> goes back to <see langword="false"/> (bind it two-way, as with
/// <see cref="RefreshView"/>). Setting <see cref="IsRefreshing"/> to <see langword="true"/> from code shows the
/// indicator without running the command: the code that set it does the work. Without a template the indicator is a
/// <see cref="RefreshRing"/>.
/// </para>
/// </remarks>
public partial class PullToRefreshView : ContentView
{
	/// <summary>
	/// The bindable property of <see cref="Command"/>.
	/// </summary>
	public static readonly BindableProperty CommandProperty =
		BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(PullToRefreshView));

	/// <summary>
	/// The bindable property of <see cref="CommandParameter"/>.
	/// </summary>
	public static readonly BindableProperty CommandParameterProperty =
		BindableProperty.Create(nameof(CommandParameter), typeof(object), typeof(PullToRefreshView));

	/// <summary>
	/// The bindable property of <see cref="IsRefreshing"/>.
	/// </summary>
	public static readonly BindableProperty IsRefreshingProperty =
		BindableProperty.Create(nameof(IsRefreshing), typeof(bool), typeof(PullToRefreshView), false, BindingMode.TwoWay, propertyChanged: (b, _, n) => ((PullToRefreshView)b).OnIsRefreshingChanged((bool)n));

	/// <summary>
	/// The bindable property of <see cref="IsPullEnabled"/>.
	/// </summary>
	public static readonly BindableProperty IsPullEnabledProperty =
		BindableProperty.Create(nameof(IsPullEnabled), typeof(bool), typeof(PullToRefreshView), true, propertyChanged: (b, _, n) => ((PullToRefreshView)b).tracker.IsEnabled = (bool)n);

	/// <summary>
	/// The bindable property of <see cref="Mode"/>.
	/// </summary>
	public static readonly BindableProperty ModeProperty =
		BindableProperty.Create(nameof(Mode), typeof(PullMode), typeof(PullToRefreshView), PullMode.Push, propertyChanged: (b, _, _) => ((PullToRefreshView)b).LayoutIndicator());

	/// <summary>
	/// The bindable property of <see cref="IndicatorMotion"/>.
	/// </summary>
	public static readonly BindableProperty IndicatorMotionProperty =
		BindableProperty.Create(nameof(IndicatorMotion), typeof(IndicatorMotion), typeof(PullToRefreshView), IndicatorMotion.Slide, propertyChanged: (b, _, _) => ((PullToRefreshView)b).LayoutIndicator());

	/// <summary>
	/// The bindable property of <see cref="Threshold"/>.
	/// </summary>
	public static readonly BindableProperty ThresholdProperty =
		BindableProperty.Create(nameof(Threshold), typeof(double), typeof(PullToRefreshView), double.NaN, propertyChanged: (b, _, _) => ((PullToRefreshView)b).UpdateThreshold());

	/// <summary>
	/// The bindable property of <see cref="MinimumRefreshTime"/>.
	/// </summary>
	public static readonly BindableProperty MinimumRefreshTimeProperty =
		BindableProperty.Create(nameof(MinimumRefreshTime), typeof(TimeSpan), typeof(PullToRefreshView), PullToRefreshTracker.DefaultMinimumRefreshTime, propertyChanged: (b, _, n) => ((PullToRefreshView)b).tracker.MinimumRefreshTime = (TimeSpan)n);

	/// <summary>
	/// The bindable property of <see cref="CompletionHoldTime"/>.
	/// </summary>
	public static readonly BindableProperty CompletionHoldTimeProperty =
		BindableProperty.Create(nameof(CompletionHoldTime), typeof(TimeSpan), typeof(PullToRefreshView), TimeSpan.Zero);

	/// <summary>
	/// The bindable property of <see cref="IndicatorHeight"/>.
	/// </summary>
	public static readonly BindableProperty IndicatorHeightProperty =
		BindableProperty.Create(nameof(IndicatorHeight), typeof(double), typeof(PullToRefreshView), DefaultIndicatorHeight, propertyChanged: (b, _, _) => ((PullToRefreshView)b).OnIndicatorHeightChanged());

	/// <summary>
	/// The bindable property of <see cref="IndicatorOffset"/>.
	/// </summary>
	public static readonly BindableProperty IndicatorOffsetProperty =
		BindableProperty.Create(nameof(IndicatorOffset), typeof(double), typeof(PullToRefreshView), 0d, propertyChanged: (b, _, _) => ((PullToRefreshView)b).LayoutIndicator());

	/// <summary>
	/// The bindable property of <see cref="IndicatorTemplate"/>.
	/// </summary>
	public static readonly BindableProperty IndicatorTemplateProperty =
		BindableProperty.Create(nameof(IndicatorTemplate), typeof(DataTemplate), typeof(PullToRefreshView), propertyChanged: (b, _, _) => ((PullToRefreshView)b).CreateIndicator());

	/// <summary>
	/// The bindable property of <see cref="IsHapticFeedbackEnabled"/>.
	/// </summary>
	public static readonly BindableProperty IsHapticFeedbackEnabledProperty =
		BindableProperty.Create(nameof(IsHapticFeedbackEnabled), typeof(bool), typeof(PullToRefreshView), true);

	/// <summary>
	/// The bindable property of <see cref="PullResistance"/>.
	/// </summary>
	public static readonly BindableProperty PullResistanceProperty =
		BindableProperty.Create(nameof(PullResistance), typeof(double), typeof(PullToRefreshView), 0.55d);

	/// <summary>
	/// The bindable property of <see cref="RefreshingAnnouncement"/>.
	/// </summary>
	public static readonly BindableProperty RefreshingAnnouncementProperty =
		BindableProperty.Create(nameof(RefreshingAnnouncement), typeof(string), typeof(PullToRefreshView), "Refreshing");

	/// <summary>
	/// The bindable property of <see cref="RefreshedAnnouncement"/>.
	/// </summary>
	public static readonly BindableProperty RefreshedAnnouncementProperty =
		BindableProperty.Create(nameof(RefreshedAnnouncement), typeof(string), typeof(PullToRefreshView), "Refresh complete");

	/// <summary>
	/// The default height of the indicator.
	/// </summary>
	public const double DefaultIndicatorHeight = 80;

	/// <summary>
	/// The longest pull, as a multiple of the height of the indicator (Android and the overlay on iOS).
	/// </summary>
	internal const double MaximumPullFactor = 1.6;

	/// <summary>
	/// Duration, in milliseconds, of the movements of the indicator animated by the control (overlay on iOS).
	/// </summary>
	private const uint GapAnimationMilliseconds = 220;

	/// <summary>
	/// The name of the animation of the indicator.
	/// </summary>
	private const string GapAnimationName = "appr.gap";

	/// <summary>
	/// The size of the default indicator (a <see cref="RefreshRing"/>).
	/// </summary>
	private const double DefaultRingSize = 36;

	/// <summary>
	/// A width larger than any screen, for the clip of the pinned indicator (only its height matters).
	/// </summary>
	private const double UnboundedWidth = 100_000;

	/// <summary>
	/// The logic of the pull.
	/// </summary>
	private readonly PullToRefreshTracker tracker = new() { Threshold = DefaultIndicatorHeight };

	/// <summary>
	/// The binding context of the indicator.
	/// </summary>
	private readonly PullIndicatorContext context = new();

	/// <summary>
	/// The area of the indicator, clipped: the indicator slides in from its top edge.
	/// </summary>
	private readonly Grid indicatorClip = new() { VerticalOptions = LayoutOptions.Start, IsClippedToBounds = true, InputTransparent = true, IsVisible = false, ZIndex = 1 };

	/// <summary>
	/// The indicator, as tall as <see cref="IndicatorHeight"/>.
	/// </summary>
	private readonly ContentView indicatorHost = new() { VerticalOptions = LayoutOptions.Start, InputTransparent = true };

	/// <summary>
	/// The uncovered part of the pinned indicator.
	/// </summary>
	private readonly RectangleGeometry pinnedClip = new();

	/// <summary>
	/// The phase notified last.
	/// </summary>
	private PullState notifiedState;

	/// <summary>
	/// The list the gesture is attached to.
	/// </summary>
	private CollectionView? list;

	/// <summary>
	/// The space above the content (or, in overlay, the distance the indicator came down), from the platform.
	/// </summary>
	private double gap;

	/// <summary>
	/// Initializes a new instance of the <see cref="PullToRefreshView"/> class.
	/// </summary>
	public PullToRefreshView()
	{
		this.indicatorHost.BindingContext = this.context;
		this.indicatorClip.Add(this.indicatorHost);

		ControlTemplate = new ControlTemplate(() =>
		{
			var root = new Grid();
			root.Add(new ContentPresenter());
			root.Add(this.indicatorClip);
			return root;
		});

		this.tracker.Changed += (_, _) => this.OnTrackerChanged();
		this.tracker.RefreshRequested += (_, _) => this.StartRefresh();
#if ANDROID || IOS
		Announcer = text => SemanticScreenReader.Default.Announce(text);
#endif
		this.CreateIndicator();
		this.LayoutIndicator();
	}

	/// <summary>
	/// Raised when the phase changes.
	/// </summary>
	public event EventHandler<PullStateChangedEventArgs>? StateChanged;

	/// <summary>
	/// Raised at every movement of the pull.
	/// </summary>
	public event EventHandler<PullChangedEventArgs>? PullChanged;

	/// <summary>
	/// Raised when a pull starts a refresh, before <see cref="Command"/> runs.
	/// </summary>
	public event EventHandler? Refreshing;

	/// <summary>
	/// Gets or sets the command run by a pull past <see cref="Threshold"/>.
	/// </summary>
	public ICommand? Command
	{
		get => (ICommand?)GetValue(CommandProperty);
		set => SetValue(CommandProperty, value);
	}

	/// <summary>
	/// Gets or sets the parameter of <see cref="Command"/>.
	/// </summary>
	public object? CommandParameter
	{
		get => GetValue(CommandParameterProperty);
		set => SetValue(CommandParameterProperty, value);
	}

	/// <summary>
	/// Gets or sets a value indicating whether the refresh is running. Set to <see langword="true"/> by a pull; set from
	/// code, it shows the indicator without running <see cref="Command"/>. The refresh ends when it goes back to
	/// <see langword="false"/>. Two-way by default.
	/// </summary>
	public bool IsRefreshing
	{
		get => (bool)GetValue(IsRefreshingProperty);
		set => SetValue(IsRefreshingProperty, value);
	}

	/// <summary>
	/// Gets or sets a value indicating whether a new pull can start (e.g. only when the list has items). It does not
	/// affect a refresh started from code.
	/// </summary>
	public bool IsPullEnabled
	{
		get => (bool)GetValue(IsPullEnabledProperty);
		set => SetValue(IsPullEnabledProperty, value);
	}

	/// <summary>
	/// Gets or sets how the indicator appears: the content moves down (<see cref="PullMode.Push"/>, default) or the
	/// indicator comes down over it (<see cref="PullMode.Overlay"/>). Change it while nothing is in progress.
	/// </summary>
	public PullMode Mode
	{
		get => (PullMode)GetValue(ModeProperty);
		set => SetValue(ModeProperty, value);
	}

	/// <summary>
	/// Gets or sets how the indicator comes into view in push mode: it moves with the content
	/// (<see cref="IndicatorMotion.Slide"/>, default) or stays still and the content uncovers it
	/// (<see cref="IndicatorMotion.Pinned"/>: its top appears first).
	/// </summary>
	public IndicatorMotion IndicatorMotion
	{
		get => (IndicatorMotion)GetValue(IndicatorMotionProperty);
		set => SetValue(IndicatorMotionProperty, value);
	}

	/// <summary>
	/// Gets or sets the distance to pull before the release starts a refresh. When not set (<see cref="double.NaN"/>,
	/// the default) it is <see cref="IndicatorHeight"/>: the indicator is entirely visible when the release starts the
	/// refresh.
	/// </summary>
	public double Threshold
	{
		get => (double)GetValue(ThresholdProperty);
		set => SetValue(ThresholdProperty, value);
	}

	/// <summary>
	/// Gets or sets the minimum time the refresh stays visible, so that a very fast refresh does not just flash the
	/// indicator (default 0.6 seconds).
	/// </summary>
	public TimeSpan MinimumRefreshTime
	{
		get => (TimeSpan)GetValue(MinimumRefreshTimeProperty);
		set => SetValue(MinimumRefreshTimeProperty, value);
	}

	/// <summary>
	/// Gets or sets how long the indicator stays in <see cref="PullState.Completing"/> before going away (default
	/// zero): the time to show a result, such as "Updated ✓".
	/// </summary>
	public TimeSpan CompletionHoldTime
	{
		get => (TimeSpan)GetValue(CompletionHoldTimeProperty);
		set => SetValue(CompletionHoldTimeProperty, value);
	}

	/// <summary>
	/// Gets or sets the height of the indicator: the space kept above the content while refreshing (default 80).
	/// </summary>
	public double IndicatorHeight
	{
		get => (double)GetValue(IndicatorHeightProperty);
		set => SetValue(IndicatorHeightProperty, value);
	}

	/// <summary>
	/// Gets or sets the distance of the indicator from the top of the control: the height of a header drawn over the
	/// top of the list, so the indicator appears under it (default 0).
	/// </summary>
	public double IndicatorOffset
	{
		get => (double)GetValue(IndicatorOffsetProperty);
		set => SetValue(IndicatorOffsetProperty, value);
	}

	/// <summary>
	/// Gets or sets the indicator; its binding context is a <see cref="PullIndicatorContext"/>, and its root view may
	/// implement <see cref="IPullToRefreshIndicator"/>. When <see langword="null"/>, a <see cref="RefreshRing"/>.
	/// </summary>
	public DataTemplate? IndicatorTemplate
	{
		get => (DataTemplate?)GetValue(IndicatorTemplateProperty);
		set => SetValue(IndicatorTemplateProperty, value);
	}

	/// <summary>
	/// Gets or sets a value indicating whether a light haptic feedback marks the threshold (iOS only, like the system
	/// pull-to-refresh).
	/// </summary>
	public bool IsHapticFeedbackEnabled
	{
		get => (bool)GetValue(IsHapticFeedbackEnabledProperty);
		set => SetValue(IsHapticFeedbackEnabledProperty, value);
	}

	/// <summary>
	/// Gets or sets how much of the movement of the finger becomes pull (Android, and the overlay on iOS; in push mode
	/// on iOS the list bounces with its own resistance). Default 0.55.
	/// </summary>
	public double PullResistance
	{
		get => (double)GetValue(PullResistanceProperty);
		set => SetValue(PullResistanceProperty, value);
	}

	/// <summary>
	/// Gets or sets what the screen reader says when a refresh starts (default "Refreshing"; empty for nothing).
	/// Set it in the language of the app.
	/// </summary>
	public string? RefreshingAnnouncement
	{
		get => (string?)GetValue(RefreshingAnnouncementProperty);
		set => SetValue(RefreshingAnnouncementProperty, value);
	}

	/// <summary>
	/// Gets or sets what the screen reader says when a refresh ends (default "Refresh complete"; empty for nothing).
	/// Set it in the language of the app.
	/// </summary>
	public string? RefreshedAnnouncement
	{
		get => (string?)GetValue(RefreshedAnnouncementProperty);
		set => SetValue(RefreshedAnnouncementProperty, value);
	}

	/// <summary>
	/// Gets the current phase.
	/// </summary>
	public PullState State => this.tracker.State;

	/// <summary>
	/// Gets the logic of the pull, used by the platform code.
	/// </summary>
	internal PullToRefreshTracker Tracker => this.tracker;

	/// <summary>
	/// Gets a value indicating whether a new pull can start now.
	/// </summary>
	internal bool CanStartPull => IsEnabled && IsPullEnabled && this.list != null && this.tracker.State == PullState.Idle;

	/// <summary>
	/// Gets the space above the content (or, in overlay, the distance the indicator came down), in device independent
	/// units.
	/// </summary>
	internal double Gap => this.gap;

	/// <summary>
	/// Gets the longest pull, in device independent units.
	/// </summary>
	internal double MaximumPull => IndicatorHeight * MaximumPullFactor;

	/// <summary>
	/// Gets or sets what speaks to the screen reader (replaced by the tests).
	/// </summary>
	internal Action<string>? Announcer { get; set; }

	/// <summary>
	/// Called by the platform with the space above the content: the indicator slides into it.
	/// </summary>
	/// <param name="space">The space, in device independent units.</param>
	internal void OnPlatformGap(double space)
	{
		this.gap = Math.Max(0, space);
		this.LayoutIndicator();
	}

	/// <summary>
	/// Moves the indicator with an animation of the control, when the platform does not move the content (overlay).
	/// </summary>
	/// <param name="to">The final distance of the indicator, in device independent units.</param>
	/// <param name="completed">Runs at the end, or <see langword="null"/>.</param>
	internal void AnimateGap(double to, Action? completed)
	{
		this.AbortAnimation(GapAnimationName);

		if (Math.Abs(this.gap - to) < 0.5)
		{
			this.OnPlatformGap(to);
			completed?.Invoke();
			return;
		}

		new Animation(this.OnPlatformGap, this.gap, to, Easing.CubicOut).Commit(
			this,
			GapAnimationName,
			length: GapAnimationMilliseconds,
			finished: (_, cancelled) =>
			{
				if (!cancelled)
				{
					completed?.Invoke();
				}
			});
	}

	/// <summary>
	/// Stops the animation of the indicator started by <see cref="AnimateGap"/>, e.g. when a new pull starts.
	/// </summary>
	internal void StopGapAnimation() => this.AbortAnimation(GapAnimationName);

	/// <summary>
	/// Tracks the content: the gesture is attached to a <see cref="CollectionView"/> when it has its native view.
	/// </summary>
	/// <param name="propertyName">The name of the changed property.</param>
	protected override void OnPropertyChanged(string? propertyName = null)
	{
		base.OnPropertyChanged(propertyName);

		if (propertyName == ContentProperty.PropertyName)
		{
			this.SetList(Content as CollectionView);
		}
	}

	/// <summary>
	/// Attaches the gesture to the native view of the list, or detaches it.
	/// </summary>
	/// <param name="newList">The new list, or <see langword="null"/>.</param>
	private void SetList(CollectionView? newList)
	{
		if (this.list == newList)
		{
			return;
		}

		if (this.list != null)
		{
			this.list.HandlerChanged -= this.OnListHandlerChanged;
			this.DetachPlatform();
		}

		this.list = newList;

		if (this.list != null)
		{
			this.list.HandlerChanged += this.OnListHandlerChanged;
			this.OnListHandlerChanged(this.list, EventArgs.Empty);
		}
	}

	/// <summary>
	/// Attaches the gesture to the new native view of the list; a refresh in progress is shown at once.
	/// </summary>
	/// <param name="sender">The list.</param>
	/// <param name="e">Not used.</param>
	private void OnListHandlerChanged(object? sender, EventArgs e)
	{
		this.DetachPlatform();

		if (this.list?.Handler?.PlatformView is { } platformView)
		{
			this.AttachPlatform(platformView);

			if (this.tracker.State == PullState.Refreshing)
			{
				this.ExpandPlatform(animated: false);
			}
		}
	}

	/// <summary>
	/// Creates the indicator: the template, or a <see cref="RefreshRing"/>.
	/// </summary>
	private void CreateIndicator()
	{
		if (IndicatorTemplate?.CreateContent() is View custom)
		{
			this.indicatorHost.Content = custom;
			return;
		}

		var ring = new RefreshRing
		{
			WidthRequest = DefaultRingSize,
			HeightRequest = DefaultRingSize,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center,
		};

		// Typed bindings: no reflection, safe for trimmed and NativeAOT apps
		ring.SetBinding(RefreshRing.ProgressProperty, static (PullIndicatorContext context) => context.Progress);
		ring.SetBinding(RefreshRing.IsSpinningProperty, static (PullIndicatorContext context) => context.IsRefreshing);
		this.indicatorHost.Content = ring;
	}

	/// <summary>
	/// Updates the threshold (when not set) and the position of the indicator after a change of
	/// <see cref="IndicatorHeight"/>.
	/// </summary>
	private void OnIndicatorHeightChanged()
	{
		this.UpdateThreshold();
		this.LayoutIndicator();
	}

	/// <summary>
	/// Passes the threshold to the tracker: <see cref="Threshold"/>, or <see cref="IndicatorHeight"/> when not set.
	/// </summary>
	private void UpdateThreshold()
		=> this.tracker.Threshold = double.IsNaN(Threshold) || Threshold <= 0 ? IndicatorHeight : Threshold;

	/// <summary>
	/// Places the indicator under <see cref="IndicatorOffset"/>. In push mode it is in a band as tall as itself: it
	/// slides in with the content (<see cref="IndicatorMotion.Slide"/>) or is uncovered by it
	/// (<see cref="IndicatorMotion.Pinned"/>); in overlay it comes down over the content.
	/// </summary>
	private void LayoutIndicator()
	{
		double height = IndicatorHeight;
		bool overlay = Mode == PullMode.Overlay;
		bool pinned = !overlay && IndicatorMotion == IndicatorMotion.Pinned;

		// Same values at every movement: setting them again does not cause a new layout
		this.indicatorClip.VerticalOptions = overlay ? LayoutOptions.Fill : LayoutOptions.Start;
		this.indicatorClip.HeightRequest = overlay ? -1 : height;
		this.indicatorClip.TranslationY = IndicatorOffset;
		this.indicatorHost.HeightRequest = height;
		this.indicatorHost.TranslationY = overlay ? this.gap - height : pinned ? 0 : Math.Min(0, this.gap - height);
		this.indicatorClip.IsVisible = this.gap > 0;

		if (pinned)
		{
			// Only the part above the content: a new clip, without a new layout
			this.pinnedClip.Rect = new Rect(0, 0, UnboundedWidth, Math.Min(this.gap, height));
			this.indicatorClip.Clip = this.pinnedClip;
		}
		else
		{
			this.indicatorClip.Clip = null;
		}
	}

	/// <summary>
	/// Notifies the indicator, the subscribers and the screen reader of the new phase or distance.
	/// </summary>
	private void OnTrackerChanged()
	{
		PullState previous = this.notifiedState;
		PullState current = this.tracker.State;
		double progress = this.tracker.Progress;
		double distance = this.tracker.Distance;

		this.context.State = current;
		this.context.Progress = progress;
		this.context.Distance = distance;
		var indicator = this.indicatorHost.Content as IPullToRefreshIndicator;

		if (current != previous)
		{
			this.notifiedState = current;
			OnPropertyChanged(nameof(State));
			indicator?.OnStateChanged(previous, current);
			StateChanged?.Invoke(this, new PullStateChangedEventArgs(previous, current));
			this.Announce(current);
		}

		if (current is PullState.Pulling or PullState.Armed)
		{
			indicator?.OnPullChanged(progress, distance);
			PullChanged?.Invoke(this, new PullChangedEventArgs(progress, distance));
		}

		if (current == PullState.Idle && IsRefreshing)
		{
			// Set from code during a pull or while the indicator was going away: shown now. Dispatched, because the
			// platform may still be handling the end of the gesture
			this.Dispatch(this.BeginCodeRefresh);
		}
	}

	/// <summary>
	/// Tells the screen reader that a refresh started or ended.
	/// </summary>
	/// <param name="state">The new phase.</param>
	private void Announce(PullState state)
	{
		string? text = state switch
		{
			PullState.Refreshing => RefreshingAnnouncement,
			PullState.Completing => RefreshedAnnouncement,
			_ => null,
		};

		if (!string.IsNullOrEmpty(text))
		{
			Announcer?.Invoke(text);
		}
	}

	/// <summary>
	/// Handles a release past the threshold: sets <see cref="IsRefreshing"/>, raises <see cref="Refreshing"/> and runs
	/// <see cref="Command"/>. Without a command that can run or a subscriber to <see cref="Refreshing"/>, the refresh
	/// ends at once.
	/// </summary>
	private void StartRefresh()
	{
		IsRefreshing = true;
		Refreshing?.Invoke(this, EventArgs.Empty);

		if (Command is { } command && command.CanExecute(CommandParameter))
		{
			command.Execute(CommandParameter);
		}
		else if (Refreshing == null)
		{
			IsRefreshing = false;
		}
	}

	/// <summary>
	/// Handles a change of <see cref="IsRefreshing"/>: set from code, the indicator appears; back to
	/// <see langword="false"/>, it goes away.
	/// </summary>
	/// <param name="refreshing">The new value.</param>
	private void OnIsRefreshingChanged(bool refreshing)
	{
		if (refreshing)
		{
			this.BeginCodeRefresh();
		}
		else
		{
			this.EndRefresh();
		}
	}

	/// <summary>
	/// Shows the indicator for a refresh started from code, if nothing else is in progress.
	/// </summary>
	private void BeginCodeRefresh()
	{
		if (IsRefreshing && this.tracker.BeginRefresh())
		{
			this.ExpandPlatform(animated: true);
		}
	}

	/// <summary>
	/// Ends the refresh: after the minimum time the phase becomes <see cref="PullState.Completing"/>, then after
	/// <see cref="CompletionHoldTime"/> the indicator goes away.
	/// </summary>
	private async void EndRefresh()
	{
		if (this.tracker.State != PullState.Refreshing)
		{
			return;
		}

		TimeSpan remaining = this.tracker.GetRemainingRefreshTime();

		if (remaining > TimeSpan.Zero)
		{
			await Task.Delay(remaining);
		}

		// A new refresh may have started during the wait
		if (IsRefreshing || !this.tracker.Complete())
		{
			return;
		}

		TimeSpan hold = CompletionHoldTime;

		if (hold > TimeSpan.Zero)
		{
			await Task.Delay(hold);

			if (this.tracker.State != PullState.Completing)
			{
				return;
			}
		}

		this.Collapse(() =>
		{
			this.tracker.Reset();
			this.OnPlatformGap(0);
		});
	}

	/// <summary>
	/// Hides the indicator with the platform, or at once without one.
	/// </summary>
	/// <param name="completed">Runs at the end of the animation.</param>
	private void Collapse(Action completed)
	{
		bool handled = false;
		this.CollapsePlatform(completed, ref handled);

		if (!handled)
		{
			completed();
		}
	}

	/// <summary>
	/// Runs an action later on the UI thread, or at once without a dispatcher.
	/// </summary>
	/// <param name="action">The action.</param>
	private void Dispatch(Action action)
	{
		if (Dispatcher is { } dispatcher)
		{
			dispatcher.Dispatch(action);
		}
		else
		{
			action();
		}
	}

	/// <summary>
	/// Attaches the native gesture to the native view of the list (Android, iOS).
	/// </summary>
	/// <param name="platformView">The native view of the list.</param>
	partial void AttachPlatform(object platformView);

	/// <summary>
	/// Detaches the native gesture, if attached.
	/// </summary>
	partial void DetachPlatform();

	/// <summary>
	/// Shows the indicator of a refresh that did not start with a pull.
	/// </summary>
	/// <param name="animated">Whether to animate the movement.</param>
	partial void ExpandPlatform(bool animated);

	/// <summary>
	/// Hides the indicator: the content goes back to its place, then <paramref name="completed"/> runs.
	/// </summary>
	/// <param name="completed">Runs at the end of the animation.</param>
	/// <param name="handled">Set to <see langword="true"/> when the platform runs <paramref name="completed"/>.</param>
	partial void CollapsePlatform(Action completed, ref bool handled);
}
