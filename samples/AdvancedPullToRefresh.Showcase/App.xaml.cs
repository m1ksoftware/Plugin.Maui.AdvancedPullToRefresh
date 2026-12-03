// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

namespace AdvancedPullToRefresh.Showcase;

/// <summary>
/// The app: light theme, the catalog of the demos in a shell.
/// </summary>
public partial class App : Application
{
	/// <summary>
	/// Initializes a new instance of the <see cref="App"/> class.
	/// </summary>
	public App()
	{
		InitializeComponent();
		UserAppTheme = AppTheme.Light;
	}

	/// <summary>
	/// Creates the window of the app.
	/// </summary>
	/// <param name="activationState">The activation state.</param>
	/// <returns>The window.</returns>
	protected override Window CreateWindow(IActivationState? activationState) => new(new AppShell());
}
