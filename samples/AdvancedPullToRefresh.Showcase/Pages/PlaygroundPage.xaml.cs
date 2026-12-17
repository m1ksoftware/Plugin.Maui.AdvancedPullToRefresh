// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

using System.Globalization;
using AdvancedPullToRefresh.Showcase.ViewModels;
using Plugin.Maui.AdvancedPullToRefresh;

namespace AdvancedPullToRefresh.Showcase.Pages;

/// <summary>
/// Every property of the control, live, and its events.
/// </summary>
public partial class PlaygroundPage : ContentPage
{
	/// <summary>
	/// How many events the log keeps.
	/// </summary>
	private const int LogSize = 8;

	/// <summary>
	/// The feed.
	/// </summary>
	private readonly FeedViewModel feed = new();

	/// <summary>
	/// The last events, the newest first.
	/// </summary>
	private readonly List<string> events = [];

	/// <summary>
	/// The events.
	/// </summary>
	private readonly Label log = new() { FontFamily = "monospace", FontSize = 12 };

	/// <summary>
	/// The last movement of the pull.
	/// </summary>
	private readonly Label pull = new() { FontFamily = "monospace", FontSize = 12, Text = "PullChanged: –" };

	/// <summary>
	/// The threshold chosen with the slider, used when it is not automatic.
	/// </summary>
	private double threshold = 100;

	/// <summary>
	/// Whether the threshold follows the height of the indicator.
	/// </summary>
	private bool automaticThreshold = true;

	/// <summary>
	/// Initializes a new instance of the <see cref="PlaygroundPage"/> class.
	/// </summary>
	public PlaygroundPage()
	{
		InitializeComponent();
		BindingContext = this.feed;
		this.log.SetDynamicResource(Label.TextColorProperty, "TextSecondary");
		this.BuildSettings();
		SizeChanged += (_, _) => this.ApplyLayout();
	}

	/// <summary>
	/// Builds the settings: a row for every property.
	/// </summary>
	private void BuildSettings()
	{
		Settings.Add(Caption("MODE"));
		Settings.Add(this.Toggle("Overlay (list stays still)", false, on => Pull.Mode = on ? PullMode.Overlay : PullMode.Push));
		Settings.Add(this.Toggle("Pinned indicator (push mode)", false, on => Pull.IndicatorMotion = on ? IndicatorMotion.Pinned : IndicatorMotion.Slide));

		Settings.Add(Caption("GEOMETRY"));
		Settings.Add(this.Slider("Indicator height", 48, 160, Pull.IndicatorHeight, "0 pt", v => Pull.IndicatorHeight = v));
		Settings.Add(this.Toggle("Threshold = indicator height", true, on =>
		{
			this.automaticThreshold = on;
			this.ApplyThreshold();
		}));
		Settings.Add(this.Slider("Threshold (when not automatic)", 40, 200, this.threshold, "0 pt", v =>
		{
			this.threshold = v;
			this.ApplyThreshold();
		}));
		Settings.Add(this.Slider("Pull resistance", 0.3, 1, Pull.PullResistance, "0.00", v => Pull.PullResistance = v));

		Settings.Add(Caption("TIMING"));
		Settings.Add(this.Slider("Refresh duration (simulated)", 0.1, 5, this.feed.RefreshDuration.TotalSeconds, "0.0 s", v => this.feed.RefreshDuration = TimeSpan.FromSeconds(v)));
		Settings.Add(this.Slider("MinimumRefreshTime", 0, 2, Pull.MinimumRefreshTime.TotalSeconds, "0.0 s", v => Pull.MinimumRefreshTime = TimeSpan.FromSeconds(v)));
		Settings.Add(this.Slider("CompletionHoldTime", 0, 2, Pull.CompletionHoldTime.TotalSeconds, "0.0 s", v => Pull.CompletionHoldTime = TimeSpan.FromSeconds(v)));

		Settings.Add(Caption("BEHAVIOR"));
		Settings.Add(this.Toggle("Haptic feedback (iOS)", true, on => Pull.IsHapticFeedbackEnabled = on));

		var actions = new FlexLayout { Wrap = Microsoft.Maui.Layouts.FlexWrap.Wrap, JustifyContent = Microsoft.Maui.Layouts.FlexJustify.Start };
		actions.Add(this.Action("Refresh from code", () => _ = this.feed.RefreshFromCodeAsync(), primary: true));
		actions.Add(this.Action("Clear", this.feed.Clear));
		actions.Add(this.Action("Fill", this.feed.Fill));
		Settings.Add(actions);

		Settings.Add(Caption("EVENTS"));
		Settings.Add(this.pull);
		Settings.Add(this.log);
	}

	/// <summary>
	/// Places the settings under the list, or beside it in a wide window.
	/// </summary>
	private void ApplyLayout()
	{
		bool wide = Width > 700 && Width > Height;
		Root.RowDefinitions = wide ? [new RowDefinition(GridLength.Star)] : [new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)];
		Root.ColumnDefinitions = wide ? [new ColumnDefinition(GridLength.Star), new ColumnDefinition(360)] : [new ColumnDefinition(GridLength.Star)];
		Grid.SetRow(Panel, wide ? 0 : 1);
		Grid.SetColumn(Panel, wide ? 1 : 0);
		PanelScroll.MaximumHeightRequest = wide ? double.PositiveInfinity : Math.Max(200, Height * 0.45);
	}

	/// <summary>
	/// Applies the threshold: automatic (not set) or the one of the slider.
	/// </summary>
	private void ApplyThreshold() => Pull.Threshold = this.automaticThreshold ? double.NaN : this.threshold;

	/// <summary>
	/// Adds an event to the log.
	/// </summary>
	/// <param name="text">The event.</param>
	private void Log(string text)
	{
		this.events.Insert(0, $"{DateTime.Now:mm:ss.fff}  {text}");

		if (this.events.Count > LogSize)
		{
			this.events.RemoveAt(LogSize);
		}

		this.log.Text = string.Join(Environment.NewLine, this.events);
	}

	/// <summary>
	/// Logs a change of phase.
	/// </summary>
	/// <param name="sender">The control.</param>
	/// <param name="e">The phases.</param>
	private void OnStateChanged(object? sender, PullStateChangedEventArgs e) => this.Log($"StateChanged {e.Previous} → {e.Current}");

	/// <summary>
	/// Shows the last movement of the pull.
	/// </summary>
	/// <param name="sender">The control.</param>
	/// <param name="e">Progress and distance.</param>
	private void OnPullChanged(object? sender, PullChangedEventArgs e)
		=> this.pull.Text = string.Create(CultureInfo.InvariantCulture, $"PullChanged: progress {e.Progress:0.00} · {e.Distance:0} pt");

	/// <summary>
	/// Logs a refresh started by a pull.
	/// </summary>
	/// <param name="sender">The control.</param>
	/// <param name="e">Not used.</param>
	private void OnRefreshing(object? sender, EventArgs e) => this.Log("Refreshing (command runs)");

	/// <summary>
	/// Creates the title of a group of settings.
	/// </summary>
	/// <param name="text">The title.</param>
	/// <returns>The label.</returns>
	private static Label Caption(string text) => new() { Text = text, Style = (Style)Application.Current!.Resources["Caption"], Margin = new Thickness(0, 8, 0, 0) };

	/// <summary>
	/// Creates a setting with a slider and its value.
	/// </summary>
	/// <param name="name">The name.</param>
	/// <param name="minimum">The minimum.</param>
	/// <param name="maximum">The maximum.</param>
	/// <param name="value">The initial value.</param>
	/// <param name="format">The format of the value.</param>
	/// <param name="apply">Applies a new value.</param>
	/// <returns>The setting.</returns>
	private View Slider(string name, double minimum, double maximum, double value, string format, Action<double> apply)
	{
		var shown = new Label { HorizontalOptions = LayoutOptions.End, FontAttributes = FontAttributes.Bold, Text = value.ToString(format, CultureInfo.InvariantCulture) };
		var slider = new Slider { Minimum = minimum, Maximum = maximum, Value = value };
		slider.ValueChanged += (_, e) =>
		{
			shown.Text = e.NewValue.ToString(format, CultureInfo.InvariantCulture);
			apply(e.NewValue);
		};

		var row = new Grid { ColumnDefinitions = [new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)], RowDefinitions = [new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)] };
		row.Add(new Label { Text = name });
		row.Add(shown, 1, 0);
		row.Add(slider, 0, 1);
		Grid.SetColumnSpan(slider, 2);
		return row;
	}

	/// <summary>
	/// Creates a setting with a switch.
	/// </summary>
	/// <param name="name">The name.</param>
	/// <param name="value">The initial value.</param>
	/// <param name="apply">Applies a new value.</param>
	/// <returns>The setting.</returns>
	private View Toggle(string name, bool value, Action<bool> apply)
	{
		var toggle = new Switch { IsToggled = value, HorizontalOptions = LayoutOptions.End };
		toggle.Toggled += (_, e) => apply(e.Value);

		var row = new Grid { ColumnDefinitions = [new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)] };
		row.Add(new Label { Text = name, VerticalOptions = LayoutOptions.Center });
		row.Add(toggle, 1, 0);
		return row;
	}

	/// <summary>
	/// Creates an action button.
	/// </summary>
	/// <param name="text">The text.</param>
	/// <param name="action">What it does.</param>
	/// <param name="primary">Whether it is the main action.</param>
	/// <returns>The button.</returns>
	private Button Action(string text, Action action, bool primary = false)
	{
		var button = new Button { Text = text, Margin = new Thickness(0, 0, 8, 8) };

		if (!primary)
		{
			button.Style = (Style)Application.Current!.Resources["SecondaryButton"];
		}

		button.Clicked += (_, _) => action();
		return button;
	}
}
