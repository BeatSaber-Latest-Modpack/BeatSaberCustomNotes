using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using CustomNotes.Models;
using CustomNotes.Utilities;
using IPA.Utilities;
using SiraUtil.Zenject;

namespace CustomNotes.Managers;

internal class NoteDataLoader : IAsyncInitializable, IDisposable, INoteDataLoader
{
    private readonly NoteFileManager noteFileManager;
    private readonly NotesLoader notesLoader;
    private readonly NoteCache noteCache;

    private readonly string notesDirectory = Path.Combine(UnityGame.InstallPath, "CustomNotes");

    private NoteDataLoader(NoteFileManager noteFileManager, NotesLoader notesLoader, NoteCache noteCache)
    {
        this.noteFileManager = noteFileManager;
        this.notesLoader = notesLoader;
        this.noteCache = noteCache;
    }

    private Dictionary<string, NoteMetadata> customNotes = [];
    private CustomNoteData? loadedNote;

    public bool IsLoaded { get; private set; }
    public IReadOnlyCollection<NoteMetadata> CustomNotes => customNotes.Values;

    public event Action? CustomNotesChanged;
    
    public async Task InitializeAsync(CancellationToken token) => await Load(token);
    public void Dispose() => Clear();

    public bool HasCustomNote(string? hash) => !string.IsNullOrEmpty(hash) && customNotes.ContainsKey(hash!);

    public CustomNoteData? LoadCustomNote(string? hash)
    {
        if (loadedNote != null && loadedNote.Metadata.File.Hash == hash) return loadedNote;

        UnloadNote();
        if (string.IsNullOrEmpty(hash) || !customNotes.TryGetValue(hash!, out var metadata)) return null;

        var stopwatch = Stopwatch.StartNew();
        loadedNote = notesLoader.LoadCustomNote(metadata.File);
        Plugin.Log.Debug($"Loaded '{metadata.File.FileInfo.Name}' in {stopwatch.ElapsedMilliseconds}ms");
        return loadedNote;
    }

    public async Task Load(CancellationToken token)
    {
        if (IsLoaded)
        {
            return;
        }

        var stopwatch = Stopwatch.StartNew();
        Directory.CreateDirectory(notesDirectory);
        MaterialSwapper.FindReplacements();

        await Task.Run(noteCache.Load, token);
        var files = await noteFileManager.ReloadAllFiles(token);

        var loadedNotes = new Dictionary<string, NoteMetadata>();
        var infos = new Dictionary<string, NoteInfo>();
        var newNotes = 0;
        foreach (var file in files)
        {
            if (loadedNotes.ContainsKey(file.Hash)) continue;

            if (!noteCache.TryGetInfo(file.Hash, out var info))
            {
                newNotes++;
                // Continues in the next frame, so the game doesn't freeze when there are many
                await Task.Yield();
                try
                {
                    info = notesLoader.LoadInfo(file);
                }
                catch (Exception ex)
                {
                    // Not cached, in case it can be loaded another time
                    loadedNotes.Add(file.Hash, CustomNoteData.Error(file, ex).Metadata);
                    continue;
                }
            }

            infos.Add(file.Hash, info);
            loadedNotes.Add(file.Hash, new(file, info, string.Empty));
        }

        customNotes = loadedNotes;
        await Task.Run(() => noteCache.Update(files, infos), token);
        Plugin.Log.Notice($"Found {customNotes.Count} custom notes ({newNotes} new) in {stopwatch.ElapsedMilliseconds}ms");
        
        IsLoaded = true;
        CustomNotesChanged?.Invoke();
    }
    
    public async Task Reload()
    {
        Clear();
        await InitializeAsync(CancellationToken.None);
    }
    
    public void Clear()
    {
        UnloadNote();
        customNotes = [];
        IsLoaded = false;
        CustomNotesChanged?.Invoke();
    }

    private void UnloadNote()
    {
        loadedNote?.Dispose();
        loadedNote = null;
    }
}