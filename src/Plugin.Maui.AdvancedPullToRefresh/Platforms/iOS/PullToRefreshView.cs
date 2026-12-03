// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

using UIKit;

namespace Plugin.Maui.AdvancedPullToRefresh;

/// <summary>
/// iOS part of <see cref="PullToRefreshView"/>: the gesture on the scroll view of the list.
/// </summary>
public partial class PullToRefreshView
{
	/// <summary>
	/// The observer of the scroll view of the list.
	/// </summary>
	private Platforms.iOS.PullScrollObserver? observer;

	/// <summary>
	/// Finds the scroll view of the list (the native view, or a view inside it) and follows it.
	/// </summary>
	/// <param name="platformView">The native view of the list.</param>
	partial void AttachPlatform(object platformView)
	{
		if (platformView is UIView view && FindScrollView(view) is { } scrollView)
		{
			this.observer = new Platforms.iOS.PullScrollObserver(scrollView, this);
		}
	}

	/// <summary>
	/// Stops following the scroll view.
	/// </summary>
	partial void DetachPlatform()
	{
		this.observer?.Dispose();
		this.observer = null;
	}

	/// <summary>
	/// Shows the indicator of a refresh that did not start with a pull.
	/// </summary>
	/// <param name="animated">Whether to animate the movement.</param>
	partial void ExpandPlatform(bool animated) => this.observer?.Expand(animated);

	/// <summary>
	/// Hides the indicator.
	/// </summary>
	/// <param name="completed">Runs at the end of the animation.</param>
	/// <param name="handled">Set when the list is followed: the observer runs <paramref name="completed"/>.</param>
	partial void CollapsePlatform(Action completed, ref bool handled)
	{
		if (this.observer is { } current)
		{
			handled = true;
			current.Collapse(completed);
		}
	}

	/// <summary>
	/// Finds the first scroll view in a view and its children.
	/// </summary>
	/// <param name="view">The view.</param>
	/// <returns>The scroll view, or <see langword="null"/>.</returns>
	private static UIScrollView? FindScrollView(UIView view)
	{
		if (view is UIScrollView scrollView)
		{
			return scrollView;
		}

		foreach (UIView child in view.Subviews)
		{
			if (FindScrollView(child) is { } found)
			{
				return found;
			}
		}

		return null;
	}
}
