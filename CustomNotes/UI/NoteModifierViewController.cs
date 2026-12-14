using System;
using System.Collections.Generic;
using System.ComponentModel;
using BeatSaberMarkupLanguage.Attributes;
using BeatSaberMarkupLanguage.Components.Settings;
using BeatSaberMarkupLanguage.GameplaySetup;
using CustomNotes.Managers;
using CustomNotes.Models;
using Zenject;

namespace CustomNotes.UI;

/*
 * View Controller for the Custom Notes selection found under the Mods tab in the Modifiers View
 * Allows for hotswapping notes without going to main menu or leaving TA lobby
 */
internal class NoteModifierViewController : IInitializable, IDisposable, INotifyPropertyChanged
{
    private readonly PluginConfig config;
    private readonly INoteDataLoader noteDataLoader;
    private readonly GameplaySetup gameplaySetup;

    private NoteModifierViewController(PluginConfig config, INoteDataLoader noteDataLoader, GameplaySetup gameplaySetup)
    {
        this.config = config;
        this.noteDataLoader = noteDataLoader;
        this.gameplaySetup = gameplaySetup;
    }

    private bool parsed;
    private bool needsSetup = true;
    
    [UIValue("notes-list")] private readonly List<object> notesList = [];
    [UIComponent("notes-dropdown")] private readonly DropDownListSetting notesDropdown = null!;

    public event PropertyChangedEventHandler? PropertyChanged;

    [UIAction("#post-parse")]
    public void PostParse()
    {
        parsed = true;
    }
    
    public void Initialize()
    {
        noteDataLoader.CustomNotesChanged += CustomNotesChanged;
        gameplaySetup.AddTab("Custom Notes", "CustomNotes.UI.BSML.noteModifier.bsml", this);
    }

    public void Dispose()
    {
        noteDataLoader.CustomNotesChanged -= CustomNotesChanged;
        gameplaySetup.RemoveTab("Custom Notes");
    }

    public void ParentControllerActivated()
    {
        PropertyChanged?.Invoke(this, new(nameof(ModEnabled)));
        PropertyChanged?.Invoke(this, new(nameof(NoteSize)));
        PropertyChanged?.Invoke(this, new(nameof(HmdOnly)));
        PropertyChanged?.Invoke(this, new(nameof(AutoDisable)));
        
        SetupList();
    }

    public void SelectionChanged(object selectedCell)
    {
        config.LastNote = selectedCell is DropdownListItem item ? item.Metadata.File.Hash : null;
    }

    public bool ModEnabled
    {
        get => config.Enabled;
        set
        {
            config.Enabled = value;
            PropertyChanged?.Invoke(this, new(nameof(ModEnabled)));
        }
    }

    public object DropdownValue => GetSelectedNote();
    private object GetSelectedNote()
    {
        foreach (var value in notesDropdown.Values)
            if (value is DropdownListItem item && item.Metadata.File.Hash == config.LastNote)
                return value;
        return "Default";
    }

    public float NoteSize
    {
        get => config.NoteSize;
        set
        {
            config.NoteSize = value;
            PropertyChanged?.Invoke(this, new(nameof(NoteSize)));
        }
    }

    public bool HmdOnly
    {
        get => config.HmdOnly;
        set
        {
            config.HmdOnly = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HmdOnly)));
        }
    }

    public bool AutoDisable
    {
        get => config.AutoDisable;
        set
        {
            config.AutoDisable = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AutoDisable)));
        }
    }

    private void CustomNotesChanged()
    {
        needsSetup = true;
        SetupList();
    }

    private void SetupList()
    {
        if (!parsed) return;

        if (!needsSetup)
        {
            // Another note can have been selected in the main menu
            notesDropdown.ReceiveValue();
            return;
        }

        notesList.Clear();
        notesList.Add("Default");
        foreach (var customNote in noteDataLoader.CustomNotes)
        {
            notesList.Add(new DropdownListItem(customNote));
        }

        notesDropdown.Values = notesList;
        notesDropdown.UpdateChoices();
        notesDropdown.ReceiveValue();

        needsSetup = false;
    }
    
    private class DropdownListItem
    {
        public DropdownListItem(NoteMetadata metadata) => Metadata = metadata;
        public NoteMetadata Metadata { get; }
        public override string ToString() => Metadata.Info.Name;
    }
}