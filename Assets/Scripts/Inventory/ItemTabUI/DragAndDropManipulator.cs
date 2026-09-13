using System;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.UIElements;

public class DragAndDropManipulator : PointerManipulator
{

    readonly Action<VisualElement> m_onDrop;
    Vector2 m_pointerStartPanel;
    Vector2 m_elementStartWorld;


    //capture the size of the original and change it to absolute so visual element size does not change 
    bool m_isDragging;
    public DragAndDropManipulator(
        VisualElement target,
        Action<VisualElement> onDrop = null
        )
    {
        this.target = target;
        m_onDrop = onDrop;
    }
    protected override void RegisterCallbacksOnTarget()
    {
        target.RegisterCallback<PointerDownEvent>(OnPointerDown);
        target.RegisterCallback<PointerMoveEvent>(OnPointerMove);
        target.RegisterCallback<PointerUpEvent>(OnPointerUp);
        target.RegisterCallback<PointerCaptureOutEvent>(OnPointerCaptureOut);
    }



    protected override void UnregisterCallbacksFromTarget()
    {
        target.RegisterCallback<PointerDownEvent>(OnPointerDown);
        target.RegisterCallback<PointerMoveEvent>(OnPointerMove);
        target.RegisterCallback<PointerUpEvent>(OnPointerUp);
        target.RegisterCallback<PointerCaptureOutEvent>(OnPointerCaptureOut);

    }


    private void OnPointerDown(PointerDownEvent evt)
    {

        if (evt.button != 0) return;

        m_isDragging = true;

        target.style.position = Position.Absolute;

        m_pointerStartPanel = evt.position;
        m_elementStartWorld = target.worldBound.position;

        target.BringToFront();

        target.CapturePointer(evt.pointerId);

        evt.StopPropagation();
    }
    private void OnPointerUp(PointerUpEvent evt)
    {
        if (!m_isDragging || !target.HasPointerCapture(evt.pointerId)) return;

        target.ReleasePointer(evt.pointerId);

        evt.StopPropagation();
    }

    private void OnPointerMove(PointerMoveEvent evt)
    {

        if (!m_isDragging || !target.HasPointerCapture(evt.pointerId)) return;

        VisualElement parent = target.parent;

        if (parent == null) return;

        Vector2 pointerCurrent = (Vector2)evt.position;
        Vector2 pointerDelta = pointerCurrent - m_pointerStartPanel;

        Vector2 newWorld = m_elementStartWorld + pointerDelta;

        Vector2 newLocal = parent.WorldToLocal(newWorld);

        target.style.left = newLocal.x;
        target.style.top = newLocal.y;

        evt.StopPropagation();
    }

    private void OnPointerCaptureOut(PointerCaptureOutEvent evt)
    {
        m_onDrop?.Invoke(target);
        SnapBackToStart();

        m_isDragging = false;

    }

    //VisualElement FindClosestSlot(bool requireOverlap)
    //{
    //    if (target.panel == null) return null;

    //    VisualElement root = target.panel.visualTree;


    //    return null;
    //}

    void SnapBackToStart()
    {
        if (target.parent == null) return;

        Vector2 localStart = target.parent.WorldToLocal(m_elementStartWorld);
        target.style.left = localStart.x;
        target.style.top = localStart.y;
    }
}
