// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

namespace Plugin.Maui.AdvancedPullToRefresh.Tests;

/// <summary>
/// The tests that create MAUI controls: some of them replace <c>Application.Current</c>, a global of the process, so
/// they never run in parallel with other tests.
/// </summary>
[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class ApplicationCollection
{
	/// <summary>
	/// The name of the collection.
	/// </summary>
	public const string Name = "MAUI application";
}
