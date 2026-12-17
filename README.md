<div align="center">

<img src="https://raw.githubusercontent.com/m1ksoftware/Plugin.Maui.AdvancedPullToRefresh/master/assets/icon.png" width="96" alt="" />

# Advanced Pull-to-Refresh for .NET MAUI

**Pull-to-refresh for `CollectionView` with an indicator of your own.**<br />
A ring around your logo, an arrow that turns, bouncing dots, a Lottie animation: you design it, the control drives it.

[![NuGet](https://img.shields.io/nuget/v/Plugin.Maui.AdvancedPullToRefresh.svg?label=NuGet&color=5B5BF7)](https://www.nuget.org/packages/Plugin.Maui.AdvancedPullToRefresh/)
[![Downloads](https://img.shields.io/nuget/dt/Plugin.Maui.AdvancedPullToRefresh.svg?label=Downloads&color=5B5BF7)](https://www.nuget.org/packages/Plugin.Maui.AdvancedPullToRefresh/)
[![CI](https://github.com/m1ksoftware/Plugin.Maui.AdvancedPullToRefresh/actions/workflows/ci.yml/badge.svg)](https://github.com/m1ksoftware/Plugin.Maui.AdvancedPullToRefresh/actions/workflows/ci.yml)
![.NET](https://img.shields.io/badge/.NET-10%20%7C%2011-512BD4)
![Platforms](https://img.shields.io/badge/platforms-Android%20%7C%20iOS-3D3AC4)
[![License: MIT](https://img.shields.io/badge/license-MIT-22A06B.svg)](https://github.com/m1ksoftware/Plugin.Maui.AdvancedPullToRefresh/blob/master/LICENSE)

| Your brand | Overlay | Bouncing dots | Turning arrow |
|:---:|:---:|:---:|:---:|
| <img src="https://raw.githubusercontent.com/m1ksoftware/Plugin.Maui.AdvancedPullToRefresh/master/assets/demo/brand.gif" width="200" alt="A ring around a logo that fills while pulling" /> | <img src="https://raw.githubusercontent.com/m1ksoftware/Plugin.Maui.AdvancedPullToRefresh/master/assets/demo/overlay.gif" width="200" alt="A floating indicator over a still list" /> | <img src="https://raw.githubusercontent.com/m1ksoftware/Plugin.Maui.AdvancedPullToRefresh/master/assets/demo/dots.gif" width="200" alt="Three dots that appear and bounce" /> | <img src="https://raw.githubusercontent.com/m1ksoftware/Plugin.Maui.AdvancedPullToRefresh/master/assets/demo/arrow.gif" width="200" alt="An arrow that turns past the threshold" /> |

</div>

## Why

`RefreshView` shows the indicator of the system: you can change its color, nothing more. It does not tell how far the
user pulled, so it cannot drive an animation of your own.

`PullToRefreshView` does the opposite: it handles the **native gesture**, the **phases** and the **command**, and gives
your indicator everything it needs to come alive: how far the pull is from the threshold, when releasing starts the
refresh, when the refresh runs and when it ends.

## Features

- 🎨 **Any indicator**: a `DataTemplate` driven by bindings, or a view that reacts in code (`IPullToRefreshIndicator`)
- 📱 **Native gesture** on Android and iOS: the list moves on the platform, no layout pass while pulling
- ⬇️ **Push or overlay**: the list moves down with the finger (iOS style) or stays still while the indicator comes
  down over it (Material style)
- 📌 **Slide or pinned**: the indicator moves with the list, or stays still and the list uncovers it from the top
- 🧭 **Header over the list**: the indicator appears below a translucent header (`IndicatorOffset`)
- ⌨️ **Refresh from code**: set `IsRefreshing` and the same indicator shows the first load or a refresh button
- ⏱️ **Polished timing**: a minimum refresh time (no flashing) and a hold time to show a result such as "Updated ✓"
- ♿ **Accessible**: screen reader announcements at the start and at the end of the refresh, in your language
- 📳 **Haptic feedback** at the threshold on iOS, as the system pull-to-refresh
- 🌀 **`RefreshRing` included**: a progress ring that spins on the render thread, so it keeps turning while the UI
  thread is busy
- 🧪 **Tested** logic, **.NET 10 (LTS) and .NET 11**

## Getting started

```shell
dotnet add package Plugin.Maui.AdvancedPullToRefresh
```

```csharp
// MauiProgram.cs
builder
    .UseMauiApp<App>()
    .UseAdvancedPullToRefresh();
```

```xml
<ContentPage xmlns:ptr="clr-namespace:Plugin.Maui.AdvancedPullToRefresh;assembly=Plugin.Maui.AdvancedPullToRefresh">

    <ptr:PullToRefreshView IsRefreshing="{Binding IsRefreshing}"
                           Command="{Binding RefreshCommand}">
        <CollectionView ItemsSource="{Binding Items}" />
    </ptr:PullToRefreshView>

</ContentPage>
```

That's it: without a template the indicator is a `RefreshRing` that fills while pulling and spins while refreshing.

A release past the threshold sets `IsRefreshing` to `true` and runs `Command`; the refresh ends when your code sets
`IsRefreshing` back to `false` (two-way binding, as with `RefreshView`):

```csharp
[RelayCommand]
private async Task RefreshAsync()
{
    Items = await this.service.LoadAsync();
    IsRefreshing = false;
}
```

## Your indicator

`IndicatorTemplate` is a `DataTemplate` whose binding context is a `PullIndicatorContext`:

| Property | Description |
|---|---|
| `State` | `Idle`, `Pulling`, `Armed` (past the threshold: releasing starts the refresh), `Refreshing`, `Completing` |
| `Progress` | From 0 to 1 towards the threshold; 1 while refreshing |
| `Distance` | Distance pulled, in device independent units (beyond the threshold too) |
| `IsPulling`, `IsArmed`, `IsRefreshing`, `IsCompleting` | The phases as booleans, handy for triggers |

### A ring around your logo

```xml
<ptr:PullToRefreshView IsRefreshing="{Binding IsRefreshing}"
                       Command="{Binding RefreshCommand}"
                       IndicatorHeight="116"
                       IndicatorMotion="Pinned">
    <ptr:PullToRefreshView.IndicatorTemplate>
        <DataTemplate x:DataType="ptr:PullIndicatorContext">
            <VerticalStackLayout Spacing="6" HorizontalOptions="Center" VerticalOptions="Center">
                <Grid WidthRequest="52" HeightRequest="52">
                    <ptr:RefreshRing Progress="{Binding Progress}" IsSpinning="{Binding IsRefreshing}" Color="#F2476A" />
                    <Image Source="logo.png" WidthRequest="26" HeightRequest="26" />
                </Grid>
                <Label Text="Pull to refresh" HorizontalTextAlignment="Center">
                    <Label.Triggers>
                        <DataTrigger TargetType="Label" Binding="{Binding IsArmed}" Value="True">
                            <Setter Property="Text" Value="Release to refresh" />
                        </DataTrigger>
                        <DataTrigger TargetType="Label" Binding="{Binding IsRefreshing}" Value="True">
                            <Setter Property="Text" Value="Refreshing…" />
                        </DataTrigger>
                    </Label.Triggers>
                </Label>
            </VerticalStackLayout>
        </DataTemplate>
    </ptr:PullToRefreshView.IndicatorTemplate>

    <CollectionView ItemsSource="{Binding Items}" />
</ptr:PullToRefreshView>
```

`IndicatorMotion="Pinned"` keeps the indicator still while the list uncovers it from the top: the ring is visible from
the beginning of the pull and fills while the finger moves.

### An indicator in code

For animations that bindings cannot express, the root view of the template can implement `IPullToRefreshIndicator`:

```csharp
public sealed class ArrowIndicator : ContentView, IPullToRefreshIndicator
{
    private readonly Image arrow = new() { Source = "arrow_down.png", WidthRequest = 22, HeightRequest = 22 };

    public ArrowIndicator() => Content = arrow;

    public void OnPullChanged(double progress, double distance) => arrow.Opacity = 0.3 + (0.7 * progress);

    public void OnStateChanged(PullState previous, PullState current)
    {
        double angle = current == PullState.Armed ? 180 : 0;
        this.Animate("turn", new Animation(v => arrow.Rotation = v, arrow.Rotation, angle), length: 160);
    }
}
```

```xml
<ptr:PullToRefreshView.IndicatorTemplate>
    <DataTemplate>
        <local:ArrowIndicator />
    </DataTemplate>
</ptr:PullToRefreshView.IndicatorTemplate>
```

The control also raises `StateChanged`, `PullChanged` and `Refreshing`, and exposes `State`.

## How it looks

| | |
|---|---|
| **`Mode="Push"`** (default) | The list moves down with the finger and the indicator appears in the space above it |
| **`Mode="Overlay"`** | The list stays still and the indicator comes down over it |
| **`IndicatorMotion="Slide"`** (default) | Push mode: the indicator moves with the list, its bottom edge appears first |
| **`IndicatorMotion="Pinned"`** | Push mode: the indicator stays still and the list uncovers it, its top edge appears first |
| **`IndicatorOffset`** | The height of a header drawn over the list: the indicator appears below it |

The threshold is, by default, the height of the indicator: when the release starts the refresh, the indicator is
entirely visible.

**Tip — the color above the list.** On iOS the list bounces: the space uncovered above the first item shows the
background of the `CollectionView`. Give the list the color of what is above it (the page, a header) and give the
items their own background, otherwise a white band appears between a colored header and the indicator. The Showcase
does this: gray list, white rows.

<p align="center"><img src="https://raw.githubusercontent.com/m1ksoftware/Plugin.Maui.AdvancedPullToRefresh/master/assets/demo/header.gif" width="240" alt="A translucent header over the list: the indicator appears under it" /></p>

## Refresh from code

Setting `IsRefreshing` to `true` from code shows the indicator **without running the command**: the code that set it is
doing the work. Use it for the first load, or for a refresh button: screen reader and keyboard users cannot pull, and
the same indicator shows their refresh too.

```csharp
public async Task LoadAsync()
{
    IsRefreshing = true;          // the indicator appears
    Items = await this.service.LoadAsync();
    IsRefreshing = false;         // and goes away
}
```

`IsPullEnabled` only controls the gesture (e.g. no pull on an empty list): a refresh from code is always shown.

## Accessibility

- The screen reader announces the start and the end of a refresh: set `RefreshingAnnouncement` and
  `RefreshedAnnouncement` in the language of your app (empty for silence).
- The pull is a gesture: offer a refresh button or menu item too, and set `IsRefreshing` from its command (see above).
- `RefreshRing` is hidden from screen readers: describe the state with the texts of your template.

## Properties

| Property | Default | Description |
|---|---|---|
| `Command`, `CommandParameter` | — | Run by a release past the threshold |
| `IsRefreshing` | `false` | Two-way. Set by a pull; set from code, shows the indicator without the command. The refresh ends when it goes back to `false` |
| `IsPullEnabled` | `true` | Whether a new pull can start (e.g. only when the list has items) |
| `Mode` | `Push` | `Push`: the list moves down. `Overlay`: the indicator comes down over the list |
| `IndicatorMotion` | `Slide` | Push mode. `Slide`: the indicator moves with the list. `Pinned`: the list uncovers it |
| `Threshold` | height of the indicator | Distance to pull before the release starts a refresh |
| `IndicatorHeight` | 80 | Height of the indicator: the space kept above the list while refreshing |
| `IndicatorOffset` | 0 | Distance of the indicator from the top: the height of a header drawn over the list |
| `IndicatorTemplate` | `RefreshRing` | Your indicator |
| `MinimumRefreshTime` | 0.6 s | Minimum time the refresh stays visible |
| `CompletionHoldTime` | 0 | Time the indicator stays in `Completing` before going away, to show a result |
| `PullResistance` | 0.55 | Part of the movement of the finger that becomes pull (Android, and overlay on iOS) |
| `IsHapticFeedbackEnabled` | `true` | Light haptic feedback at the threshold (iOS) |
| `RefreshingAnnouncement` | "Refreshing" | What the screen reader says when a refresh starts |
| `RefreshedAnnouncement` | "Refresh complete" | What the screen reader says when it ends |

`RefreshRing`, for your templates: `Progress`, `IsSpinning`, `Color`, `TrackColor`, `Thickness`. Its rotation runs on
the render thread of the platform (Core Animation, `AnimatedVectorDrawable`).

**Colors and dark theme.** `RefreshRing` draws a gray arc on a light gray circle. To change its colors everywhere,
the ring shown without a template included, or to make it readable in the dark theme, add an implicit style to the
resources of the app (`App.xaml`, with the `ptr` namespace):

```xml
<Style TargetType="ptr:RefreshRing">
    <Setter Property="Color" Value="{AppThemeBinding Light=#5F6368, Dark=#E8EAED}" />
    <Setter Property="TrackColor" Value="{AppThemeBinding Light=#E3E3E3, Dark=#3C4043}" />
</Style>
```

## How it works

- **iOS**: the control follows the offset and the pan gesture of the list. In push mode the list bounces beyond its top
  and, at the release past the threshold, a top content inset keeps it down while refreshing, as `UIRefreshControl`
  does. In overlay the list is held at its top and the movement of the finger moves the indicator.
- **Android**: a `RecyclerView.OnItemTouchListener` sees the touches before the items. When the list is at its top and
  the finger moves down, the touches become the pull: the list moves with a translation (push) or stays still
  (overlay). The stretch overscroll of the list is turned off, as it would compete with the pull.
- The logic (phases, threshold, minimum time) is `PullToRefreshTracker`: platform independent and unit tested.

## Showcase app

[`samples/AdvancedPullToRefresh.Showcase`](https://github.com/m1ksoftware/Plugin.Maui.AdvancedPullToRefresh/tree/master/samples/AdvancedPullToRefresh.Showcase) has a demo for every feature and a
playground with every property live and the events of the control. The same app builds for both versions of .NET:

```shell
dotnet build samples/AdvancedPullToRefresh.Showcase -f net11.0-android -t:Run
dotnet build samples/AdvancedPullToRefresh.Showcase -f net10.0-android -t:Run
dotnet build samples/AdvancedPullToRefresh.Showcase -f net11.0-ios -t:Run
```

The catalog shows the versions of .NET and MAUI the app runs on. The environment variable `PTR_DEMO` opens a demo at
start (`default`, `brand`, `arrow`, `dots`, `overlay`, `header`, `code`, `playground`), handy for recordings:
`SIMCTL_CHILD_PTR_DEMO=overlay xcrun simctl launch booted com.m1ksoftware.ptrshowcase`. The app is light; `PTR_THEME=dark`
starts it in the dark theme (`SIMCTL_CHILD_PTR_THEME=dark`).

## Limits

- `CollectionView` only, for now (`ScrollView` support is planned).
- Android and iOS. On other platforms the control shows its content without the pull.
- On iOS, a refresh from code in push mode shows the indicator if the list is at its top, as `UIRefreshControl`.

## Roadmap

- `ScrollView` support
- Mac Catalyst
- Windows
- A maximum pull distance and configurable easing of the animations

Ideas and bugs: [open an issue](https://github.com/m1ksoftware/Plugin.Maui.AdvancedPullToRefresh/issues).

## Contributing

Pull requests are welcome. Build and test with `scripts/pack.sh` (macOS, the .NET SDK of `global.json`, the MAUI
workload and Xcode). Every public member has XML documentation and the logic has unit tests. Releases:
[docs/RELEASING.md](https://github.com/m1ksoftware/Plugin.Maui.AdvancedPullToRefresh/blob/master/docs/RELEASING.md).

## Support the project

Advanced Pull-to-Refresh is completely free. If you are using it, have used it, like it, or simply want to say thanks
and support my work, buy me a coffee! ☕

[![Buy me a coffee](https://img.shields.io/badge/Buy%20me%20a%20coffee-FFDD00?style=for-the-badge&logo=buymeacoffee&logoColor=black)](https://buymeacoffee.com/m1ksoftware)

A star on GitHub, an issue or a pull request help a lot too. Thank you!

## License

[MIT](https://github.com/m1ksoftware/Plugin.Maui.AdvancedPullToRefresh/blob/master/LICENSE) © 2026 Michele Nucci
