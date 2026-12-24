using System;
using System.Linq;
using UnityEditor.Graphs;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.UIElements;

public class DragAndDropManipulator : PointerManipulator
{

    readonly Action<VisualElement, VisualElement> m_onDrop;
    readonly Action<VisualElement> m_onDragOut;

    //query not working with members declared. Check up on why
    readonly string m_slotContainerName;
    readonly string m_slotClassName;

    Vector2 m_pointerStartPanel;
    Vector2 m_elementStartWorld;

    bool m_isDragging;

    private VisualElement m_root;
    private VisualElement m_slotsRoot;

    public DragAndDropManipulator(
        VisualElement target,
        Action<VisualElement, VisualElement> onDrop = null,
        Action<VisualElement> onDragOut = null,
        string slotContainerName = "slots-container",
        string slotClassName = "slot"
        )
    {
        this.target = target;
        m_onDrop = onDrop;
        m_onDragOut = onDragOut;
        m_slotContainerName = slotContainerName;
        m_slotClassName = slotClassName;

        m_root = target.panel.visualTree;
        m_slotsRoot = string.IsNullOrEmpty(m_slotContainerName)
            ? m_root
            : m_root.Q<VisualElement>("slots-container");
        ;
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
        DragTarget(evt);
        
        evt.StopPropagation();
    }

    private void OnPointerCaptureOut(PointerCaptureOutEvent evt)
    {
        if (!m_isDragging) return;

        VisualElement closestSlot = FindClosestSlot(requireOverlap: true);

        if (closestSlot == null)
        {
            SnapToElement(target, target.parent);
        }
        else if (HasData(closestSlot))
        {
            ItemSO slotData = (ItemSO)target.dataSource;
            ItemSO closestSlotData = (ItemSO)closestSlot.dataSource;

            VisualElement slotParent = target.parent;
            VisualElement closestSlotChild = closestSlot.Children().First();
            SnapToElement(target, closestSlot);
            SnapToElement(closestSlotChild, slotParent);

            //swap slots
        }
        else if (!HasData(closestSlot))
        {
            SnapToElement(target, closestSlot);


        }
        //SnapToCenter(closestSlot);
        m_isDragging = false;

        m_onDrop?.Invoke(target, closestSlot);

    }

    private bool HasData(VisualElement slot)
    {
        return slot.dataSource == null;
    }

    VisualElement FindClosestSlot(bool requireOverlap)
    {
        if (target.panel == null) 
            return null;

        if (m_slotsRoot == null) 
            return null;

        var slots = m_slotsRoot.Query<VisualElement>(className: "slot").ToList();

 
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

    private void SetDragValues(PointerDownEvent evt)
    {
        m_isDragging = true;

        target.style.position = Position.Absolute;

        m_pointerStartPanel = evt.position;
        m_elementStartWorld = target.worldBound.position;

        target.CapturePointer(evt.pointerId);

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
        parent.BringToFront();
        parent.parent.BringToFront();

        if (!target.worldBound.Overlaps(m_slotsRoot.worldBound))
        {
            m_onDragOut?.Invoke(target);
        }
    }


    void SnapToElement(VisualElement t, VisualElement element)
    {
        m_onDrop?.Invoke(t, element);
        if (t.parent == null)
            return;
        Vector2 slotCenterWorld = element.worldBound.center;
        Vector2 itemSize = new Vector2(t.resolvedStyle.width, target.resolvedStyle.height);

        Vector2 desiredWorld = slotCenterWorld - (itemSize * 0.5f);
        Vector2 desiredLocal = target.parent.WorldToLocal(desiredWorld);
        t.style.left = desiredLocal.x;
        t.style.top = desiredLocal.y;
    }
}
