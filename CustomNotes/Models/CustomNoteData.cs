using System;
using System.Collections.Generic;
using CustomNotes.Utilities;
using UnityEngine;

namespace CustomNotes.Models;

internal class CustomNoteData : IDisposable
{
    private readonly AssetBundle? assetBundle;
    private readonly IReadOnlyList<GameObject> runtimeObjects;

    public CustomNoteData(AssetBundle? assetBundle, NoteMetadata metadata, INotePrefab? prefab, IReadOnlyList<GameObject>? runtimeObjects = null)
    {
        this.assetBundle = assetBundle;
        this.runtimeObjects = runtimeObjects ?? [];
        Metadata = metadata;
        Prefab = prefab;
    }

    public NoteMetadata Metadata { get; }
    public INotePrefab? Prefab { get; }

    public static CustomNoteData Error(NoteFileInfo file, Exception exception)
    {
        Plugin.Log.Warn($"Problem encountered when loading '{file.FileInfo.Name}'\n{exception}");

        var message = $"File: '{file.FileInfo.Name}'" +
                      "\n\nThis file failed to load." +
                      "\n\nThis may have been caused by having duplicated files, another note with the" +
                      " same name already exists or that the custom note is simply just broken." +
                      "\n\nThe best thing is probably just to delete it!";
        return new(null, new(file, new("", "", Utils.GetErrorIcon()), message), null);
    }

    private static bool isQuitting;

    static CustomNoteData()
    {
        Application.quitting += () => isQuitting = true;
    }

    public void Dispose()
    {
        // Unity has already torn down every object by the time containers are disposed on quit
        if (isQuitting) return;

        // Runtime objects parented under the bundle's prefab must be destroyed before the bundle is unloaded,
        // otherwise unloading frees them without unregistering them and Unity ends up with dangling objects
        foreach (var runtimeObject in runtimeObjects)
        {
            if (runtimeObject) UnityEngine.Object.DestroyImmediate(runtimeObject);
        }
        if (assetBundle) assetBundle.Unload(true);
    }
}