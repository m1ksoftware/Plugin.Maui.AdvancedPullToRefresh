// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

using AndroidX.RecyclerView.Widget;

namespace Plugin.Maui.AdvancedPullToRefresh;

/// <summary>
/// Android part of <see cref="PullToRefreshView"/>: the gesture on the <c>RecyclerView</c> of the list.
/// </summary>
public partial class PullToRefreshView
{
	/// <summary>
	/// The controller of the touches of the list.
	/// </summary>
	private Platforms.Android.PullTouchController? controller;

	/// <summary>
	/// Finds the <c>RecyclerView</c> of the list (the native view, or a view inside it) and follows its touches.
	/// </summary>
	/// <param name="platformView">The native view of the list.</param>
	partial void AttachPlatform(object platformView)
	{
		if (platformView is global::Android.Views.View view && FindList(view) is { } recycler)
		{
			this.controller = new Platforms.Android.PullTouchController(recycler, this);
		}
	}

	/// <summary>
	/// Stops following the list.
	/// </summary>
	partial void DetachPlatform()
	{
		this.controller?.Detach();
		this.controller = null;
	}

	/// <summary>
	/// Shows the indicator of a refresh that did not start with a pull.
	/// </summary>
	/// <param name="animated">Whether to animate the movement.</param>
	partial void ExpandPlatform(bool animated) => this.controller?.Expand(animated);

	/// <summary>
	/// Hides the indicator.
	/// </summary>
	/// <param name="completed">Runs at the end of the animation.</param>
	/// <param name="handled">Set when the list is followed: the controller runs <paramref name="completed"/>.</param>
	partial void CollapsePlatform(Action completed, ref bool handled)
	{
		if (this.controller is { } current)
		{
			handled = true;
			current.Collapse(completed);
		}
	}

	/// <summary>
	/// Finds the first <c>RecyclerView</c> in a view and its children.
	/// </summary>
	/// <param name="view">The view.</param>
	/// <returns>The list, or <see langword="null"/>.</returns>
	private static RecyclerView? FindList(global::Android.Views.View view)
	{
		if (view is RecyclerView recycler)
		{
			return recycler;
		}

		if (view is global::Android.Views.ViewGroup group)
		{
			for (int i = 0; i < group.ChildCount; i++)
			{
				if (group.GetChildAt(i) is { } child && FindList(child) is { } found)
				{
					return found;
				}
			}
		}

		return null;
	}
}
