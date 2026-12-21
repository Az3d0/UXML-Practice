using System;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.UIElements;

public class DragAndDropManipulator : PointerManipulator
{

    readonly Action<VisualElement, VisualElement> m_onDrop;

    readonly string m_slotContainerName;
    readonly string m_slotClassName;

    Vector2 m_pointerStartPanel;
    Vector2 m_elementStartWorld;

    bool m_isDragging;
    public DragAndDropManipulator(
        VisualElement target,
        Action<VisualElement, VisualElement> onDrop = null,
        string slotContainerName = "slots-container",
        string slotClassName = "slot"
        )
    {
        this.target = target;
        m_onDrop = onDrop;
        m_slotContainerName = slotContainerName;
        m_slotClassName = slotClassName;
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

        SetDragValues(evt);
    }


    private void OnPointerUp(PointerUpEvent evt)
    {
        if (!m_isDragging || !target.HasPointerCapture(evt.pointerId)) return;

        target.ReleasePointer(evt.pointerId);

        evt.StopPropagation();
    }

    private void OnPointerMove(PointerMoveEvent evt)
    {
        DragTarget(evt);
        
        evt.StopPropagation();
    }

    private void OnPointerCaptureOut(PointerCaptureOutEvent evt)
    {
        if (!m_isDragging) return;

        VisualElement closestSlot = FindClosestSlot(requireOverlap: true);

        if(closestSlot == null)
        {
            SnapToElement(target, target.parent);
        }

        SnapToCenter(closestSlot);
        m_isDragging = false;

        m_onDrop?.Invoke(target, closestSlot);


    }

    VisualElement FindClosestSlot(bool requireOverlap)
    {
        if (target.panel == null) 
            return null;

        VisualElement root = target.panel.visualTree;
        Debug.Log($"VE root: {root}");

        VisualElement slotsRoot = string.IsNullOrEmpty(m_slotContainerName)
            ? root
            : root.Q<VisualElement>("slots-container");

        if (slotsRoot == null) 
            return null;

        var slots = slotsRoot.Query<VisualElement>(className: "slot").ToList();

        Debug.Log($"SlotsRoot: {slots.Count}");

        if (slots.Count == 0) 
            return null;


        VisualElement closestSlot = null;
        float bestDistanceSq = float.MaxValue;
        foreach (VisualElement slot in slots)
        {
            if (requireOverlap && !target.worldBound.Overlaps(slot.worldBound))
                continue;
            float distanceSq =
                (slot.worldBound.center - target.worldBound.center).sqrMagnitude;

            if (distanceSq < bestDistanceSq)
            {
                bestDistanceSq = distanceSq;
                closestSlot = slot;
            }
        }
        return closestSlot;
    }

    private void SnapToCenter(VisualElement slot)
    {
        if (target.parent == null)
            return;
        Vector2 slotCenterWorld = slot.worldBound.center;
        Vector2 itemSize = new Vector2(target.resolvedStyle.width, target.resolvedStyle.height);

        Vector2 desiredWorld = slotCenterWorld - (itemSize * 0.5f);
        Vector2 desiredLocal = target.parent.WorldToLocal(desiredWorld);
        target.style.left = desiredLocal.x;
        target.style.top = desiredLocal.y;
    }

    private void SetDragValues(PointerDownEvent evt)
    {
        m_isDragging = true;

        target.style.position = Position.Absolute;

        m_pointerStartPanel = evt.position;
        m_elementStartWorld = target.worldBound.position;

        target.BringToFront();

        target.CapturePointer(evt.pointerId);

        evt.StopPropagation();
    }

    private void DragTarget(PointerMoveEvent evt)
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
    }


    void SnapToElement(VisualElement target, VisualElement parent)
    {
        Vector2 localStart = parent.WorldToLocal(m_elementStartWorld);
        target.style.left = localStart.x;
        target.style.top = localStart.y;
    }
}
