using System;
using System.Collections.Generic;
using BeatSaberMarkupLanguage.Attributes;
using BeatSaberMarkupLanguage.Components;
using BeatSaberMarkupLanguage.ViewControllers;
using CustomNotes.Managers;
using CustomNotes.Models;
using CustomNotes.Utilities;
using HMUI;
using UnityEngine;
using Zenject;

namespace CustomNotes.UI;

[HotReload(RelativePathToLayout = "./BSML/noteList.bsml")]
[ViewDefinition("CustomNotes.UI.BSML.noteList.bsml")]
internal class NoteListViewController : BSMLAutomaticViewController
{
    [Inject] private readonly PluginConfig config = null!;
    [Inject] private readonly INoteDataLoader noteDataLoader = null!;
    [Inject] private readonly ColorSchemesSettings colorSchemesSettings = null!;
    [Inject] private readonly NotePreview preview = null!;

    private readonly Dictionary<CustomListTableData.CustomCellInfo, string> cellValueMap = new();
    private readonly Dictionary<string, int> valueIndexMap = new();

    private bool isReloading;
    private IReadOnlyCollection<NoteMetadata>? listedNotes;
    
    public Action<CustomNoteData>? CustomNoteChanged;
        
    [UIComponent("noteList")] private readonly CustomListTableData customListTableData = null!;
    
    [UIAction("#post-parse")]
    public void PostParse()
    {
        SetupList();
    }

    protected override void DidActivate(bool firstActivation, bool addedToHierarchy, bool screenSystemEnabling)
    {
        base.DidActivate(firstActivation, addedToHierarchy, screenSystemEnabling);

        noteDataLoader.CustomNotesChanged += CustomNotesChanged;

        // They can be found or reloaded while the menu is closed
        if (listedNotes != noteDataLoader.CustomNotes) SetupList();
        else customListTableData.TableView.SelectCellWithIdx(GetSelectedIndex());
        ShowSelectedNote();
    }

    protected override void DidDeactivate(bool removedFromHierarchy, bool screenSystemDisabling)
    {
        base.DidDeactivate(removedFromHierarchy, screenSystemDisabling);
        noteDataLoader.CustomNotesChanged -= CustomNotesChanged;
        preview.ClearNotes();
    }
    
    public async void ReloadButtonClicked()
    {
        if (isReloading) return;

        try
        {
            isReloading = true;
            // These belong to the bundle that is about to be unloaded
            preview.ClearNotes();
            await noteDataLoader.Reload();
        }
        catch (Exception ex)
        {
            Plugin.Log.Warn($"Problem encountered during reload\n{ex}");
        }
        isReloading = false;
        
        SetupList();
        ShowSelectedNote();
    }

    private void ShowSelectedNote()
    {
        // Selecting the default note before the others are known would forget which one was selected
        if (isActivated && noteDataLoader.IsLoaded) NoteListCellSelected(customListTableData.TableView, GetSelectedIndex());
    }

    public void NoteListCellSelected(TableView _, int row)
    {
        if (row < 0 || row >= customListTableData.Data.Count)
            return;
        
        preview.ClearNotes();
        
        var cell = customListTableData.Data[row];
        var hash = cellValueMap.GetValueOrDefault(cell);
        config.LastNote = hash;
        
        var selectedNote = noteDataLoader.LoadCustomNote(hash);
        if (selectedNote != null)
        {
            CustomNoteChanged?.Invoke(selectedNote);
        }
        
        InitializePreviewNotes(selectedNote);
    }
    
    public void SetupList()
    {
        customListTableData.Data.Clear();
        valueIndexMap.Clear();
        cellValueMap.Clear();

        if (!isReloading)
        {
            var defIcon = Utils.GetDefaultIcon();
            var defSprite = Sprite.Create(defIcon, new(0, 0, defIcon.width, defIcon.height), new(0.5f, 0.5f));
            customListTableData.Data.Add(new("Default", "Beat Games", defSprite));

            int i = 1;
            listedNotes = noteDataLoader.CustomNotes;
            foreach (var customNote in listedNotes)
            {
                var hash = customNote.File.Hash;
                var icon = customNote.Info.Icon;
                var name = customNote.Info.Name;
                var subName = customNote.Info.Author;
                var sprite = Sprite.Create(icon, new(0, 0, icon.width, icon.height), new(0.5f, 0.5f));
                var cell = new CustomListTableData.CustomCellInfo(name, subName, sprite);
                customListTableData.Data.Add(cell);
                valueIndexMap.Add(hash, i);
                cellValueMap.Add(cell, hash);
                i++;
            }
        }

        customListTableData.TableView.ReloadData();
        
        int selectedNote = GetSelectedIndex();
        customListTableData.TableView.ScrollToCellWithIdx(selectedNote, TableView.ScrollPositionType.Beginning, false) ;
        customListTableData.TableView.SelectCellWithIdx(selectedNote);
    }
    
    public void ScalePreviewNotes(float scale)
    {
        preview.SetScale(scale);
    }

    private void CustomNotesChanged()
    {
        SetupList();
        if (!isReloading) ShowSelectedNote();
    }

    private int GetSelectedIndex() =>
        config.LastNote == null ? 0 : valueIndexMap.GetValueOrDefault(config.LastNote, 0);

    private void InitializePreviewNotes(CustomNoteData? note)
    {
        var colorScheme = colorSchemesSettings.GetSelectedColorScheme();

        if (note?.Prefab == null)
        {
            preview.ShowDefaultNotes();
            preview.SetColors(colorScheme.saberAColor, colorScheme.saberBColor, 1f);
            return;
        }
        
        preview.SetNotes(note.Prefab);
        //preview.SetColors(colorScheme.saberAColor, colorScheme.saberBColor, note.Prefab.ColorMultiplier);
        preview.SetColors(colorScheme.saberAColor, colorScheme.saberBColor, 1f);

        ScalePreviewNotes(config.NoteSize);
    }
}