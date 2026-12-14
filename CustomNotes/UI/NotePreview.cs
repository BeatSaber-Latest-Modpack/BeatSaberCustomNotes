using CustomNotes.Managers;
using CustomNotes.Models;
using UnityEngine;

namespace CustomNotes.UI;

internal class NotePreview
{
    private static readonly Vector3 PreviewPosition = new(1.55f, 0.7f, 3.25f);
    private static readonly Vector3 PreviewRotation = new(0f, 42f, 0f);

    private readonly PreviewNote leftNoteArrow;
    private readonly PreviewNote leftNoteDot;
    private readonly PreviewNote leftChainArrow;
    private readonly PreviewNote leftChainDot;
    private readonly PreviewNote leftChainSegment;
    private readonly PreviewNote rightNoteArrow;
    private readonly PreviewNote rightNoteDot;
    private readonly PreviewNote rightChainArrow;
    private readonly PreviewNote rightChainDot;
    private readonly PreviewNote rightChainSegment;
    private readonly PreviewNote noteBomb;
    
    public NotePreview(GameResourcesManager gameResourcesManager)
    {
        var transform = new GameObject("NotePreviewContainer").transform;
        transform.SetPositionAndRotation(PreviewPosition, Quaternion.Euler(PreviewRotation));

        var leftNoteArrow = gameResourcesManager.CreateNormalGameNote(false);
        var leftNoteDot = gameResourcesManager.CreateNormalGameNote(false);
        var leftChainArrow = gameResourcesManager.CreateBurstSliderHead(false);
        var leftChainDot = gameResourcesManager.CreateBurstSliderHead(false);
        var leftChainSegment = gameResourcesManager.CreateBurstSlider(false);
        leftNoteDot.ShowDot = true;
        leftChainDot.ShowDot = true;
        var rightNoteArrow = gameResourcesManager.CreateNormalGameNote(false);
        var rightNoteDot = gameResourcesManager.CreateNormalGameNote(false);
        var rightChainArrow = gameResourcesManager.CreateBurstSliderHead(false);
        var rightChainDot = gameResourcesManager.CreateBurstSliderHead(false);
        var rightChainSegment = gameResourcesManager.CreateBurstSlider(false);
        rightNoteDot.ShowDot = true;
        rightChainDot.ShowDot = true;
        
        var noteBomb = gameResourcesManager.CreateBombNote(false);
        
        this.leftNoteArrow = new(transform, leftNoteArrow, "LeftNoteArrow", new(0f, 0.6f, 0f));
        this.leftNoteDot = new(transform, leftNoteDot, "LeftNoteDot", new(0.0f, 0.0f, 0.0f));
        this.leftChainArrow = new(transform, leftChainArrow, "LeftChainArrow", new(1.2f, 0.6f, 0f));
        this.leftChainDot = new(transform, leftChainDot, "LeftChainDot", new(1.2f, 0.175f, 0f));
        this.leftChainSegment = new(transform, leftChainSegment, "LeftChainSegment", new(1.2f, -0.15f, 0f));
        this.rightNoteArrow = new(transform, rightNoteArrow, "RightNoteArrow", new(0.6f, 0.6f, 0.0f));
        this.rightNoteDot = new(transform, rightNoteDot, "RightNoteDot", new(0.6f, 0.0f, 0.0f));
        this.rightChainArrow = new(transform, rightChainArrow, "RightChainArrow", new(1.8f, 0.6f, 0f));
        this.rightChainDot = new(transform, rightChainDot, "RightChainDot", new(1.8f, 0.175f, 0f));
        this.rightChainSegment = new(transform, rightChainSegment, "RightChainSegment", new(1.8f, -0.15f, 0f));
        this.noteBomb = new(transform, noteBomb, "NoteBomb", new(2.4f, 0.3f, 0.0f));
    }

    public void SetNotes(INotePrefab prefab)
    {
        leftNoteArrow.SetNote(prefab.LeftNoteArrow.Instantiate());
        leftNoteDot.SetNote(prefab.LeftNoteDot.Instantiate());
        leftChainArrow.SetNote(prefab.LeftChainArrow.Instantiate());
        leftChainDot.SetNote(prefab.LeftChainDot.Instantiate());
        leftChainSegment.SetNote(prefab.LeftChainSegment.Instantiate());
        rightNoteArrow.SetNote(prefab.RightNoteArrow.Instantiate());
        rightNoteDot.SetNote(prefab.RightNoteDot.Instantiate());
        rightChainArrow.SetNote(prefab.RightChainArrow.Instantiate());
        rightChainDot.SetNote(prefab.RightChainDot.Instantiate());
        rightChainSegment.SetNote(prefab.RightChainSegment.Instantiate());
        noteBomb.SetNote(prefab.Bomb.Instantiate());
    }
    
    public void SetScale(float scale)
    {
        leftNoteArrow.SetScale(scale);
        leftNoteDot.SetScale(scale);
        leftChainArrow.SetScale(scale);
        leftChainDot.SetScale(scale);
        leftChainSegment.SetScale(scale);
        rightNoteArrow.SetScale(scale);
        rightNoteDot.SetScale(scale);
        rightChainArrow.SetScale(scale);
        rightChainDot.SetScale(scale);
        rightChainSegment.SetScale(scale);
        noteBomb.SetScale(scale);
    }

    public void SetColors(Color leftColor, Color rightColor, bool colorCustomNotes)
    {
        leftNoteArrow.SetColor(leftColor, colorCustomNotes);
        leftNoteDot.SetColor(leftColor, colorCustomNotes);
        leftChainArrow.SetColor(leftColor, colorCustomNotes);
        leftChainDot.SetColor(leftColor, colorCustomNotes);
        leftChainSegment.SetColor(leftColor, colorCustomNotes);
        rightNoteArrow.SetColor(rightColor, colorCustomNotes);
        rightNoteDot.SetColor(rightColor, colorCustomNotes);
        rightChainArrow.SetColor(rightColor, colorCustomNotes);
        rightChainDot.SetColor(rightColor, colorCustomNotes);
        rightChainSegment.SetColor(rightColor, colorCustomNotes);
    }

    public void ClearNotes()
    {
        leftNoteArrow.ClearNote();
        leftNoteDot.ClearNote();
        leftChainArrow.ClearNote();
        leftChainDot.ClearNote();
        leftChainSegment.ClearNote();
        rightNoteArrow.ClearNote();
        rightNoteDot.ClearNote();
        rightChainArrow.ClearNote();
        rightChainDot.ClearNote();
        rightChainSegment.ClearNote();
        noteBomb.ClearNote();
    }

    public void ShowDefaultNotes()
    {
        leftNoteArrow.SetNote(null);
        leftNoteDot.SetNote(null);
        leftChainArrow.SetNote(null);
        leftChainDot.SetNote(null);
        leftChainSegment.SetNote(null);
        rightNoteArrow.SetNote(null);
        rightNoteDot.SetNote(null);
        rightChainArrow.SetNote(null);
        rightChainDot.SetNote(null);
        rightChainSegment.SetNote(null);
        noteBomb.SetNote(null);
    }

    private class PreviewNote
    {
        private readonly Transform container;
        private readonly INoteModel defaultNote;
        private readonly DefaultNoteModel? defaultNoteModel;

        public PreviewNote(Transform parent, INoteModel defaultNote, string name, Vector3 localPosition)
        {
            container = new GameObject(name).transform;
            container.SetParent(parent, false);
            container.localPosition = localPosition;
            
            this.defaultNote = defaultNote;
            if (defaultNote is DefaultNoteModel defaultNoteModel) 
                this.defaultNoteModel = defaultNoteModel;
            defaultNote.Transform.SetParent(container, false);
        }
        
        private INote? note;
        
        public void SetNote(INote? note)
        {
            ClearNote();
            this.note = note;
            
            if (note == null)
            {
                defaultNote.GameObject.SetActive(true);
                defaultNoteModel?.ShowNoteMesh = true;
                return;
            }

            note.Transform.SetParent(container, false);
            note.Transform.localPosition = Vector3.zero;

            if (note.UseBaseArrows && defaultNoteModel != null)
            {
                defaultNoteModel.ShowNoteMesh = false;
                defaultNoteModel.GameObject.SetActive(true);
            }
        }

        public void SetColor(Color color, bool colorCustomNote)
        {
            if (colorCustomNote) note?.SetColor(color * note.ColorMultiplier);
            defaultNote.SetColor(color);
        }
        
        public void SetScale(float scale)
        {
            note?.SetScale(scale);
            defaultNote.Transform.localScale = Vector3.one * scale;
        }

        public void ClearNote()
        {
            defaultNote.GameObject.SetActive(false);
            // Use Unity's null check, the note may already have been destroyed
            if (note is Object noteObject && noteObject) Object.Destroy(note.GameObject);
            note = null;
        }
    }
}