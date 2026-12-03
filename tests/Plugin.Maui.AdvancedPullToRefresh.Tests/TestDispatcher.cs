// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

using System.Runtime.CompilerServices;
using Microsoft.Maui.Dispatching;

namespace Plugin.Maui.AdvancedPullToRefresh.Tests;

/// <summary>
/// A dispatcher for the tests: MAUI controls need one; the actions run at once on the calling thread.
/// </summary>
internal sealed class TestDispatcher : IDispatcher, IDispatcherProvider
{
	/// <inheritdoc/>
	public bool IsDispatchRequired => false;

	/// <inheritdoc/>
	public IDispatcher? GetForCurrentThread() => this;

	/// <inheritdoc/>
	public bool Dispatch(Action action)
	{
		action();
		return true;
	}

	/// <inheritdoc/>
	public bool DispatchDelayed(TimeSpan delay, Action action)
	{
		action();
		return true;
	}

	/// <inheritdoc/>
	public IDispatcherTimer CreateTimer() => throw new NotSupportedException();

	/// <summary>
	/// Installs the dispatcher before the tests run.
	/// </summary>
#pragma warning disable CA2255 // Module initializer in a test assembly: intended
	[ModuleInitializer]
	internal static void Install() => DispatcherProvider.SetCurrent(new TestDispatcher());
#pragma warning restore CA2255
}
