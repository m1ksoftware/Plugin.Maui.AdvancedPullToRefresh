// Copyright (c) 2026 Michele Nucci.
// Licensed under the MIT License. See LICENSE in the repository root for details.

using System.ComponentModel;

namespace AdvancedPullToRefresh.Showcase.Models;

/// <summary>
/// A message of the demo feeds.
/// </summary>
/// <param name="author">Who wrote it.</param>
/// <param name="message">The text.</param>
/// <param name="time">When, as shown.</param>
/// <param name="color">The color of the avatar.</param>
public sealed class FeedItem(string author, string message, string time, Color color) : INotifyPropertyChanged
{
	/// <summary>
	/// Whether the message arrived with the last refresh.
	/// </summary>
	private bool isNew;

	/// <inheritdoc/>
	public event PropertyChangedEventHandler? PropertyChanged;

	/// <summary>
	/// Gets who wrote the message.
	/// </summary>
	public string Author { get; } = author;

	/// <summary>
	/// Gets the text.
	/// </summary>
	public string Message { get; } = message;

	/// <summary>
	/// Gets when the message arrived, as shown.
	/// </summary>
	public string Time { get; } = time;

	/// <summary>
	/// Gets the color of the avatar.
	/// </summary>
	public Color Color { get; } = color;

	/// <summary>
	/// Gets the initials of the author.
	/// </summary>
	public string Initials => string.Concat(Author.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(2).Select(p => p[0]));

	/// <summary>
	/// Gets or sets a value indicating whether the message arrived with the last refresh.
	/// </summary>
	public bool IsNew
	{
		get => this.isNew;
		set
		{
			if (this.isNew != value)
			{
				this.isNew = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsNew)));
			}
		}
	}
}
