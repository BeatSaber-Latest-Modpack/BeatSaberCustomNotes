using System;
using System.Collections.Generic;
using UnityEngine;

namespace CustomNotes.Utilities;

internal static class MaterialSwapper
{
    private static Dictionary<string, Material>? replacements;

    /// <summary>
    /// Finds the game's materials. Has to be done before a note is loaded, since materials of notes can have the same names
    /// </summary>
    public static void FindReplacements() => replacements ??= GetReplacementCandidates();

    public static void ReplaceSwappableMaterials(this GameObject gameObject)
    {
        FindReplacements();

        foreach (var renderer in gameObject.GetComponentsInChildren<Renderer>(true))
        {
            var materials = renderer.sharedMaterials;
            var changed = false;

            for (var i = 0; i < materials.Length; i++)
            {
                var oldMaterial = materials[i];
                if (!oldMaterial || !replacements!.TryGetValue(oldMaterial.name, out var replacement) || !replacement)
                {
                    continue;
                }

                var newMaterial = new Material(replacement);
                if (oldMaterial.HasColor(MaterialProps.Color))
                {
                    newMaterial.SetColor(MaterialProps.Color, oldMaterial.GetColor(MaterialProps.Color));
                }
                materials[i] = newMaterial;
                changed = true;
            }

            if (changed)
            {
                renderer.materials = materials;
            }
        }
    }

    private static Dictionary<string, Material> GetReplacementCandidates()
    {
        var replacements = new Dictionary<string, Material>(StringComparer.OrdinalIgnoreCase);

        foreach (var material in Resources.FindObjectsOfTypeAll<Material>())
        {
            if (material) replacements[material.name + "_replace"] = material;
        }

        return replacements;
    }
}