using CustomNotes.Utilities;
using UnityEngine;

namespace CustomNotes.Models;

internal class NoteInfo
{
    private Texture2D? icon;

    public NoteInfo(string? name, string? author, Texture2D icon)
    {
        Name = name ?? string.Empty;
        Author = author ?? string.Empty;
        this.icon = icon;
    }

    /// <param name="name">Name of the note</param>
    /// <param name="author">Who made the note</param>
    /// <param name="iconData">The icon as a PNG, or null for the default icon</param>
    public NoteInfo(string? name, string? author, byte[]? iconData)
    {
        Name = name ?? string.Empty;
        Author = author ?? string.Empty;
        IconData = iconData;
    }

    public string Name { get; }
    public string Author { get; }
    public byte[]? IconData { get; }

    // Only decoded once the list is shown
    public Texture2D Icon => icon != null ? icon : icon = IconData != null ? Utils.LoadTextureRaw(IconData) : Utils.GetDefaultCustomIcon();
}