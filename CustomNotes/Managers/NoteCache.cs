using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using CustomNotes.Models;
using IPA.Utilities;

namespace CustomNotes.Managers;

/// <summary>
/// Remembers what the list shows of every note, and the hash of every file, so that they don't have to be loaded on every launch
/// </summary>
internal class NoteCache
{
    // Has to change when the format or the way notes are read does
    private const int Version = 1;

    private readonly string cachePath = Path.Combine(UnityGame.UserDataPath, "CustomNotes", "cache");

    private Dictionary<string, FileEntry> files = [];
    private Dictionary<string, NoteInfo> notes = [];

    public void Load()
    {
        files = [];
        notes = [];
        if (!File.Exists(cachePath)) return;

        try
        {
            using var reader = new BinaryReader(File.OpenRead(cachePath));
            if (reader.ReadInt32() != Version) return;

            var loadedFiles = new Dictionary<string, FileEntry>();
            for (var i = reader.ReadInt32(); i > 0; i--)
            {
                loadedFiles[reader.ReadString()] = new(reader.ReadInt64(), reader.ReadInt64(), reader.ReadString());
            }

            var loadedNotes = new Dictionary<string, NoteInfo>();
            for (var i = reader.ReadInt32(); i > 0; i--)
            {
                var hash = reader.ReadString();
                var name = reader.ReadString();
                var author = reader.ReadString();
                var iconLength = reader.ReadInt32();
                loadedNotes[hash] = new(name, author, iconLength == 0 ? null : reader.ReadBytes(iconLength));
            }

            files = loadedFiles;
            notes = loadedNotes;
        }
        catch (Exception ex)
        {
            Plugin.Log.Warn($"Couldn't read the note cache, every note will be loaded again\n{ex}");
        }
    }

    public bool TryGetHash(FileInfo file, [NotNullWhen(true)] out string? hash)
    {
        hash = files.TryGetValue(file.FullName, out var entry) && entry.Matches(file) ? entry.Hash : null;
        return hash != null;
    }

    public bool TryGetInfo(string hash, [NotNullWhen(true)] out NoteInfo? info) => notes.TryGetValue(hash, out info);

    /// <summary>
    /// Replaces what's in the cache, and writes it if anything is different
    /// </summary>
    public void Update(IReadOnlyCollection<NoteFileInfo> allFiles, IReadOnlyDictionary<string, NoteInfo> allNotes)
    {
        var isSame = allFiles.Count == files.Count && allFiles.All(f => TryGetHash(f.FileInfo, out _))
            && allNotes.Count == notes.Count && allNotes.Keys.All(notes.ContainsKey);
        if (isSame) return;

        files = [];
        foreach (var file in allFiles)
        {
            files[file.FileInfo.FullName] = new(file.FileInfo.Length, file.FileInfo.LastWriteTimeUtc.Ticks, file.Hash);
        }
        notes = allNotes.ToDictionary(n => n.Key, n => n.Value);

        try
        {
            Save();
        }
        catch (Exception ex)
        {
            Plugin.Log.Warn($"Couldn't save the note cache\n{ex}");
        }
    }

    private void Save()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(cachePath)!);
        var temporaryPath = cachePath + ".tmp";

        using (var writer = new BinaryWriter(File.Create(temporaryPath)))
        {
            writer.Write(Version);

            writer.Write(files.Count);
            foreach (var (path, entry) in files)
            {
                writer.Write(path);
                writer.Write(entry.Length);
                writer.Write(entry.LastWriteTicks);
                writer.Write(entry.Hash);
            }

            writer.Write(notes.Count);
            foreach (var (hash, info) in notes)
            {
                writer.Write(hash);
                writer.Write(info.Name);
                writer.Write(info.Author);
                writer.Write(info.IconData?.Length ?? 0);
                if (info.IconData != null) writer.Write(info.IconData);
            }
        }

        File.Delete(cachePath);
        File.Move(temporaryPath, cachePath);
    }

    private class FileEntry(long length, long lastWriteTicks, string hash)
    {
        public long Length { get; } = length;
        public long LastWriteTicks { get; } = lastWriteTicks;
        public string Hash { get; } = hash;

        public bool Matches(FileInfo file) => file.Length == Length && file.LastWriteTimeUtc.Ticks == LastWriteTicks;
    }
}
