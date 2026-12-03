# Changelog

All the notable changes of the library. The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
the versions follow [Semantic Versioning](https://semver.org/).

## [Unreleased]

## [1.0.0] - 2026-12-03

First public release.

### Added

- `PullToRefreshView`: pull-to-refresh around a `CollectionView`, with the native gesture on Android and iOS.
- Custom indicators: `IndicatorTemplate` with `PullIndicatorContext` (phase, progress, distance), or
  `IPullToRefreshIndicator` for animations in code.
- `Mode`: `Push` (the list moves down) or `Overlay` (the indicator comes down over a still list).
- `IndicatorMotion`: `Slide` (the indicator moves with the list) or `Pinned` (the list uncovers it from the top).
- `IndicatorOffset`, for a header drawn over the list.
- Refresh from code: `IsRefreshing` set to `true` shows the indicator without running the command.
- `MinimumRefreshTime` and `CompletionHoldTime`.
- Screen reader announcements: `RefreshingAnnouncement`, `RefreshedAnnouncement`.
- Haptic feedback at the threshold on iOS.
- `RefreshRing`: a progress ring animated on the render thread.
- Targets: .NET 10 and .NET 11, Android 7.0 (API 24) and iOS 15 or later.

[Unreleased]: https://github.com/m1ksoftware/Plugin.Maui.AdvancedPullToRefresh/compare/v1.0.0...HEAD
[1.0.0]: https://github.com/m1ksoftware/Plugin.Maui.AdvancedPullToRefresh/releases/tag/v1.0.0
