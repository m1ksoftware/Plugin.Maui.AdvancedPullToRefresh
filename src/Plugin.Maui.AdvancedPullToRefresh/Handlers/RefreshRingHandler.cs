// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

#if ANDROID
using PlatformView = Plugin.Maui.AdvancedPullToRefresh.Platforms.Android.RefreshRingView;
#elif IOS
using PlatformView = Plugin.Maui.AdvancedPullToRefresh.Platforms.iOS.RefreshRingView;
#else
using PlatformView = System.Object;
#endif
using Microsoft.Maui.Handlers;

namespace Plugin.Maui.AdvancedPullToRefresh.Handlers;

/// <summary>
/// The handler of <see cref="RefreshRing"/>: a native view on Android and iOS.
/// </summary>
public partial class RefreshRingHandler : ViewHandler<RefreshRing, PlatformView>
{
	/// <summary>
	/// The mapper of the properties of <see cref="RefreshRing"/>.
	/// </summary>
	public static readonly IPropertyMapper<RefreshRing, RefreshRingHandler> Mapper = new PropertyMapper<RefreshRing, RefreshRingHandler>(ViewMapper)
	{
		[nameof(RefreshRing.Progress)] = MapAppearance,
		[nameof(RefreshRing.IsSpinning)] = MapAppearance,
		[nameof(RefreshRing.Color)] = MapAppearance,
		[nameof(RefreshRing.TrackColor)] = MapAppearance,
		[nameof(RefreshRing.Thickness)] = MapAppearance,
	};

	/// <summary>
	/// Initializes a new instance of the <see cref="RefreshRingHandler"/> class.
	/// </summary>
	public RefreshRingHandler()
		: base(Mapper)
	{
	}

#if ANDROID || IOS
	/// <summary>
	/// Applies the properties of the ring to the native view.
	/// </summary>
	/// <param name="handler">The handler.</param>
	/// <param name="ring">The ring.</param>
	private static void MapAppearance(RefreshRingHandler handler, RefreshRing ring)
		=> handler.PlatformView?.Update(ring.Progress, ring.IsSpinning, ring.Color, ring.TrackColor, ring.Thickness);
#else
	/// <summary>
	/// Creates the native view: none outside Android and iOS.
	/// </summary>
	/// <returns>Never returns.</returns>
	/// <exception cref="PlatformNotSupportedException">Always.</exception>
	protected override PlatformView CreatePlatformView() => throw new PlatformNotSupportedException();

	/// <summary>
	/// Applies the properties of the ring: nothing outside Android and iOS.
	/// </summary>
	/// <param name="handler">The handler.</param>
	/// <param name="ring">The ring.</param>
	private static void MapAppearance(RefreshRingHandler handler, RefreshRing ring)
	{
	}
#endif
}
