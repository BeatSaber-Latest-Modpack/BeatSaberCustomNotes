using AssetBundleLoadingTools.Utilities;
using CustomNotes.Utilities;
using UnityEngine;

namespace CustomNotes.Models;

internal class LegacyNoteSubPrefab : INoteSubPrefab
{
    private readonly GameObject noteModelPrefab;
    private readonly bool needsOpaqueTexture;
    private readonly bool useBaseArrows;
    private readonly float colorMultiplier;

    public LegacyNoteSubPrefab(GameObject noteModelPrefab, 
        bool needsOpaqueTexture,
        bool useBaseArrows = false,
        float colorMultiplier = 1f)
    {
        this.noteModelPrefab = noteModelPrefab;
        this.needsOpaqueTexture = needsOpaqueTexture;
        this.useBaseArrows = useBaseArrows;
        this.colorMultiplier = colorMultiplier;
    }

    public INote Instantiate()
    {
        if (needsOpaqueTexture) ShaderRepair.EnsureOpaqueTexture();
        var gameObject = Object.Instantiate(noteModelPrefab);
        gameObject.ReplaceSwappableMaterials();
        return LegacyNoteInstance.AddTo(gameObject, useBaseArrows, colorMultiplier);
    }
}