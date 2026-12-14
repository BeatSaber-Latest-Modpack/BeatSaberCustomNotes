using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CustomNotes.Models;

namespace CustomNotes.Managers;

internal interface INoteDataLoader
{
    /// <summary>
    /// What is known of every installed note without loading it
    /// </summary>
    IReadOnlyCollection<NoteMetadata> CustomNotes { get; }
    
    /// <summary>
    /// False until the installed notes were found, which can take until after the menu is shown
    /// </summary>
    bool IsLoaded { get; }

    event Action? CustomNotesChanged;
    
    bool HasCustomNote(string? hash);

    /// <summary>
    /// Loads a note and unloads the previous one, or does nothing if it's still loaded
    /// </summary>
    /// <returns>The note, or null if there is none with this hash. A note that fails to load has no prefab.</returns>
    CustomNoteData? LoadCustomNote(string? hash);
    
    Task Load(CancellationToken token);
    Task Reload();
    void Clear();
}