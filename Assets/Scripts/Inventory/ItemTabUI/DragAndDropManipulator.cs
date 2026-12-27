using System;
using System.Linq;
using UnityEditor.Graphs;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.UIElements;

public class DragAndDropManipulator : PointerManipulator
{

    readonly Action<SlotVE<ItemSO>, SlotVE<ItemSO>> m_onDroppedInContainer;
    readonly Action<SlotVE<ItemSO>> m_onItemDraggedOut;
    readonly Action<SlotVE<ItemSO>> m_onItemDraggedIn;
    readonly Action<SlotVE<ItemSO>> m_onItemDroppedOut;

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
        Action<SlotVE<ItemSO>> onDragOut = null,
        Action<SlotVE<ItemSO>> onDragIn= null,
        Action<SlotVE<ItemSO>, SlotVE<ItemSO>> onDrop = null,
        Action<SlotVE<ItemSO>> onDropOut = null,
        string slotContainerName = "slots-container",
        string slotClassName = "slot"
        )
    {
        this.target = target;
        m_onItemDraggedOut = onDragOut;
        m_onItemDraggedIn = onDragIn;
        m_onDroppedInContainer = onDrop;
        m_onItemDroppedOut = onDropOut;
        m_slotContainerName = slotContainerName;
        m_slotClassName = slotClassName;

        m_root = target.panel.visualTree;
        m_slotsRoot = m_root.Query<VisualElement>(className: "slots-container");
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

        //make target not draggable if there is no data assigned
        DragTarget(evt);
        
        evt.StopPropagation();
    }

    private void OnPointerCaptureOut(PointerCaptureOutEvent evt)
    {
        if (!m_isDragging) return;

        VisualElement closestSlot = FindClosestSlot(requireOverlap: true);
        SnapToElement(target, target.parent);

        SlotVE<ItemSO> targetSlotVE = new SlotVE<ItemSO>(content: target.GetFirstAncestorWithClass("slot-content"), slot: target.GetFirstAncestorWithClass("slot"));

        if (closestSlot != null)
        {
            SlotVE<ItemSO> closestSlotVE = new SlotVE<ItemSO>(content: closestSlot.Query<VisualElement>("slot-content"), slot: closestSlot);

            m_onDroppedInContainer?.Invoke(targetSlotVE, closestSlotVE);
        }
        else
        {
            m_onItemDroppedOut?.Invoke(targetSlotVE);
        }
        target.visible = true;
        m_isDragging = false;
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

        VisualElement rootSlot = target.GetFirstAncestorWithClass("slot");
        rootSlot.BringToFront();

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

        SlotVE<ItemSO> targetSlotVE = new SlotVE<ItemSO>(content: target.GetFirstAncestorWithClass("slot-content"), slot: target.GetFirstAncestorWithClass("slot"));

        if (!target.worldBound.Overlaps(m_slotsRoot.worldBound))
        {

            target.visible = false;
            m_onItemDraggedOut?.Invoke(targetSlotVE);
        }
        else
        {
            m_onItemDraggedIn?.Invoke(targetSlotVE);
            target.visible = true;

        }
    }


    void SnapToElement(VisualElement t, VisualElement element)
    {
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
