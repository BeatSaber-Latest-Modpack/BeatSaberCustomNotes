using System;
using System.Collections.Generic;
using AssetBundleLoadingTools.Models.Shaders;
using AssetBundleLoadingTools.Utilities;
using CustomNotes.Models;
using CustomNotes.Utilities;
using UnityEngine;

namespace CustomNotes.Managers;

internal class LegacyCustomNoteLoader
{
    private readonly GameResourcesManager gameResourcesManager;

    public LegacyCustomNoteLoader(GameResourcesManager gameResourcesManager)
    {
        this.gameResourcesManager = gameResourcesManager;
    }

    public CustomNoteData LoadCustomNote(NoteFileInfo file)
    {
        try
        {
            // Also converts the shaders of old notes, so they work in the current game
            var assetBundle = AssetBundleExtensions.LoadFromFile(file.FileInfo.FullName) ?? throw new InvalidOperationException("The asset bundle could not be loaded");
            return LoadFromBundle(assetBundle, file);
        }
        catch (Exception ex)
        {
            return CustomNoteData.Error(file, ex);
        }
    }

    /// <summary>
    /// Reads what the list shows of a note, without converting its shaders
    /// </summary>
    public NoteInfo LoadInfo(NoteFileInfo file)
    {
        var assetBundle = AssetBundle.LoadFromFile(file.FileInfo.FullName) ?? throw new InvalidOperationException("The asset bundle could not be loaded");
        try
        {
            var prefab = assetBundle.LoadAsset<GameObject>("assets/_customnote.prefab");
            if (!prefab || !prefab.transform.Find("NoteLeft") || !prefab.transform.Find("NoteRight"))
            {
                throw new InvalidOperationException("The asset bundle has no note");
            }

            var descriptor = prefab.GetComponent<NoteDescriptor>();
            return new(descriptor.NoteName, descriptor.AuthorName, descriptor.Icon ? Utils.CreateIcon(descriptor.Icon!) : null);
        }
        finally
        {
            assetBundle.Unload(true);
        }
    }

    private CustomNoteData LoadFromBundle(AssetBundle assetBundle, NoteFileInfo file)
    {
        var prefab = assetBundle.LoadAsset<GameObject>("assets/_customnote.prefab");
        var runtimeObjects = new List<GameObject>();

        // Old notes' shaders only draw in one eye or not at all in the current game. The Opaque Texture is only
        // turned on when a note that needs it is spawned
        var shaderInfo = ShaderRepair.FixShadersOnGameObject(prefab, new ShaderRepairOptions { Name = file.FileInfo.Name, EnableOpaqueTexture = false, GammaLighting = true });
        var needsOpaqueTexture = shaderInfo.NeedsOpaqueTexture;

        var descriptor = prefab.GetComponent<NoteDescriptor>();
        descriptor.Icon ??= Utils.GetDefaultCustomIcon();

        var noteArrowLeft = new LegacyNoteSubPrefab(prefab.transform.Find("NoteLeft").gameObject, needsOpaqueTexture);
        var noteDotLeft = GetSubPrefab("NoteDotLeft", noteArrowLeft);
        var chainArrowLeft = GetOrCreateSubPrefab("BurstSliderHeadLeft", new(0f, 0.255f, 0f), new(1f, 0.59f, 1f), noteArrowLeft);
        var chainDotLeft = GetSubPrefab("BurstSliderHeadDotLeft", chainArrowLeft);
        var chainSegmentLeft = GetOrCreateSubPrefab("BurstSliderLeft", Vector3.zero, new(1f, 0.225f, 1f), noteDotLeft);
        
        var noteArrowRight = new LegacyNoteSubPrefab(prefab.transform.Find("NoteRight").gameObject, needsOpaqueTexture);
        var noteDotRight = GetSubPrefab("NoteDotRight", noteArrowRight);
        var chainArrowRight = GetOrCreateSubPrefab("BurstSliderHeadRight", new(0f, 0.255f, 0f), new(1f, 0.59f, 1f), noteArrowRight);
        var chainDotRight = GetSubPrefab("BurstSliderHeadDotRight", chainArrowRight);
        var chainSegmentRight = GetOrCreateSubPrefab("BurstSliderRight", Vector3.zero, new(1f, 0.225f, 1f), noteDotRight);
        
        var bomb = GetBomb("NoteBomb");
        
        var noteInfo = new NoteInfo(descriptor.NoteName, descriptor.AuthorName, descriptor.Icon);
        var metadata = new NoteMetadata(file, noteInfo, string.Empty);
        
        var customNotePrefab = new LegacyNotePrefab(
            noteArrowLeft, noteDotLeft, chainArrowLeft, chainDotLeft, chainSegmentLeft,
            noteArrowRight, noteDotRight,  chainArrowRight, chainDotRight, chainSegmentRight,
            bomb,
            descriptor.UsesNoteColor, descriptor.NoteColorStrength);
            
        return new(assetBundle, metadata, customNotePrefab, runtimeObjects);

        LegacyNoteSubPrefab GetSubPrefab(string subPrefabName, LegacyNoteSubPrefab fallback)
        {
            var subPrefab = prefab.transform.Find(subPrefabName);
            return !subPrefab ? fallback : new(subPrefab.gameObject, needsOpaqueTexture);
        }
        
        LegacyNoteSubPrefab GetOrCreateSubPrefab(string subPrefabName,
            Vector3 position,
            Vector3 scale,
            LegacyNoteSubPrefab fallback)
        {
            var subPrefab = prefab.transform.Find(subPrefabName)?.gameObject;
            if (subPrefab == null)
            {
                subPrefab = new(subPrefabName);
                subPrefab.transform.SetParent(prefab.transform);
                runtimeObjects.Add(subPrefab);

                var model = fallback.Instantiate().GameObject;
                model.transform.SetParent(subPrefab.transform);
                model.transform.localPosition = position;
                model.transform.localScale = scale;
            }

            return new(subPrefab, needsOpaqueTexture, !descriptor.DisableBaseNoteArrows, descriptor.NoteColorStrength);
        }

        LegacyNoteSubPrefab GetBomb(string bombName)
        {
            var noteBomb = prefab.transform.Find(bombName)?.gameObject;
            if (noteBomb == null)
            {
                noteBomb = new(bombName);
                noteBomb.transform.SetParent(prefab.transform);
                runtimeObjects.Add(noteBomb);

                var model = gameResourcesManager.CreateBombNote(true);
                model.Transform.SetParent(noteBomb.transform, true);
                model.Transform.localPosition = Vector3.zero;
                model.Transform.localScale = Vector3.one / 0.4f;
            }

            return new(noteBomb, needsOpaqueTexture, !descriptor.DisableBaseNoteArrows, descriptor.NoteColorStrength);
        }
    }
}