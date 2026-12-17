// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

namespace AdvancedPullToRefresh.Showcase;

/// <summary>
/// The app: the catalog of the demos in a shell. Light theme, or dark with the environment variable
/// <c>PTR_THEME=dark</c> (screenshots and recordings, e.g. <c>SIMCTL_CHILD_PTR_THEME=dark</c>).
/// </summary>
public partial class App : Application
{
	/// <summary>
	/// The suffix of the colors of the light palette in <c>Colors.xaml</c>.
	/// </summary>
	private const string LightSuffix = ".Light";

	/// <summary>
	/// The suffix of the colors of the dark palette in <c>Colors.xaml</c>.
	/// </summary>
	private const string DarkSuffix = ".Dark";

	/// <summary>
	/// The names of the colors of the palette, each with a light and a dark version in <c>Colors.xaml</c>.
	/// </summary>
	private static readonly string[] PaletteColors =
	[
		"Primary", "PrimaryLight", "PrimarySoft", "Accent", "PageBackground", "HeaderBackground", "Surface", "Text",
		"TextSecondary", "Line", "Success", "BrandTrack",
	];

	/// <summary>
	/// Initializes a new instance of the <see cref="App"/> class.
	/// </summary>
	public App()
	{
		InitializeComponent();
		UserAppTheme = string.Equals(Environment.GetEnvironmentVariable("PTR_THEME"), "dark", StringComparison.OrdinalIgnoreCase)
			? AppTheme.Dark
			: AppTheme.Light;
		this.ApplyPalette();
		RequestedThemeChanged += (_, _) => this.ApplyPalette();
	}

	/// <summary>
	/// Creates the window of the app.
	/// </summary>
	/// <param name="activationState">The activation state.</param>
	/// <returns>The window.</returns>
	protected override Window CreateWindow(IActivationState? activationState) => new(new AppShell());

	/// <summary>
	/// Copies the colors of the current theme to the keys without suffix, used by the pages as dynamic resources.
	/// </summary>
	private void ApplyPalette()
	{
		string suffix = RequestedTheme == AppTheme.Dark ? DarkSuffix : LightSuffix;

		foreach (string name in PaletteColors)
		{
			// TryGetValue also looks in the merged dictionaries (Colors.xaml)
			if (!Resources.TryGetValue(name + suffix, out object color))
			{
				throw new InvalidOperationException($"Colors.xaml has no color '{name + suffix}'.");
			}

			Resources[name] = color;
		}
	}
}
