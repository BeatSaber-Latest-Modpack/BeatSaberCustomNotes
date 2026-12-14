using System.Collections.Generic;
using System.Linq;
using CameraUtils.Core;
using CustomNotes.Utilities;
using UnityEngine;

namespace CustomNotes.Components;

internal class CustomNoteColorNoteVisuals : ColorNoteVisuals
{
    private MeshRenderer[] ArrowRenderers => _arrowMeshRenderers.Concat(_circleMeshRenderers).ToArray();
    private readonly List<GameObject> duplicatedArrows = [];
    private readonly Dictionary<Transform, (Vector3 Position, Vector3 Scale)> originalArrows = [];

    public void SetColor(Color color, bool updateMaterialBlocks)
    {
        _noteColor = color;
        if (updateMaterialBlocks)
        {
            foreach (var materialPropertyBlockController in _materialPropertyBlockControllers)
            {
                materialPropertyBlockController.materialPropertyBlock.SetColor(MaterialProps.Color, color with { a = 1f });
                materialPropertyBlockController.ApplyChanges();
            }
        }
    }

    public void TurnOffVisuals()
    {
        foreach (var arrowRenderer in ArrowRenderers)
        {
            arrowRenderer.enabled = false;
        }
    }

    public void SetBaseGameVisualsLayer(VisibilityLayer layer)
    {
        foreach (var arrowRenderer in ArrowRenderers)
        {
            arrowRenderer.gameObject.layer = (int)layer;
        }
    }

    public void CreateFakeVisuals(VisibilityLayer layer)
    {
        ClearDuplicatedArrows();
        foreach (var arrowRenderer in ArrowRenderers)
        {
            DuplicateIfExists(arrowRenderer.gameObject, layer);
        }
    }

    public void CreateAndScaleFakeVisuals(VisibilityLayer layer, float scale)
    {
        ClearDuplicatedArrows();
        foreach (var arrowRenderer in ArrowRenderers)
        {
            ScaleIfExists(arrowRenderer.gameObject, layer, scale);
        }
    }

    public void ScaleVisuals(float scale)
    {
        foreach (var arrowRenderer in ArrowRenderers)
        {
            var arrow = arrowRenderer.transform;
            if (!originalArrows.TryGetValue(arrow, out var original))
            {
                // Notes are reused, so they can already have been scaled when they spawn again
                original = (arrow.localPosition, arrow.localScale);
                originalArrows.Add(arrow, original);
            }

            arrow.localPosition = original.Position * scale;
            arrow.localScale = original.Scale * scale;
        }
    }

    private void ClearDuplicatedArrows()
    {
        foreach (var arrow in duplicatedArrows)
        {
            arrow.SetActive(false);
            Destroy(arrow);
        }
        duplicatedArrows.Clear();
    }

    private GameObject? DuplicateIfExists(GameObject gameObject, VisibilityLayer layer)
    {
        if (!gameObject.activeInHierarchy)
        {
            return null;
        }

        var tempObject = Instantiate(gameObject, gameObject.transform.parent, true);
        tempObject.transform.localScale = gameObject.transform.localScale;
        tempObject.transform.localPosition = gameObject.transform.localPosition;
        tempObject.SetLayerRecursively(layer);
        CopyPropertyBlock(gameObject, tempObject);
        duplicatedArrows.Add(tempObject);
        return tempObject;
    }

    // The color of the glow is in there, which isn't copied with the object
    private static void CopyPropertyBlock(GameObject from, GameObject to)
    {
        var propertyBlock = new MaterialPropertyBlock();
        from.GetComponent<Renderer>().GetPropertyBlock(propertyBlock);
        to.GetComponent<Renderer>().SetPropertyBlock(propertyBlock);
    }

    private void ScaleIfExists(GameObject gameObject, VisibilityLayer layer, float scale)
    {
        var tempObject = DuplicateIfExists(gameObject, layer);
        if (!tempObject) return;
        
        tempObject.transform.localScale *= scale;
        tempObject.transform.localPosition *= scale;
    }
}