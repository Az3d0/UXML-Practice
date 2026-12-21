using Microsoft.Extensions.Logging.Abstractions;
using PlasticPipe.PlasticProtocol.Messages;
using System;
using System.Collections.Generic;
using TextMateSharp.Grammars;
using UnityEditor;
using UnityEditor.Graphs;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.Audio.ProcessorInstance.AvailableData;

[RequireComponent(typeof(PanelRenderer))]
public class InventoryUI : MonoBehaviour
{
    private PanelRenderer m_panelRenderer;

    private bool m_isReady;
    private static List<VisualElement> m_dragabbles = new List<VisualElement>();
    private static List<VisualElement> m_slots = new List<VisualElement>(); 

    public event Action<VisualElement> InventoryUIManipulated;

    private void Awake()
    {
        m_panelRenderer = GetComponent<PanelRenderer>();
    }

    private void OnEnable()
    {
        m_panelRenderer.RegisterUIReloadCallback(OnUIReload);

    }

    private void OnDisable()
    {
        m_isReady = false;
        if (m_panelRenderer != null)
        {
            m_panelRenderer.UnregisterUIReloadCallback(OnUIReload);
        }
    }
    private void OnUIReload(PanelRenderer panelRenderer, VisualElement rootElement)
    {
        Debug.Log("Inventory UI Reloading");
        VisualElement root = rootElement;

        m_dragabbles = root.Query<VisualElement>(className: "draggable").ToList();
        foreach (VisualElement element in m_dragabbles)
        {
            var manipulator = new DragAndDropManipulator(
                    element,
                    OnItemDropped);
            element.AddManipulator(manipulator);
        }

        m_slots = root.Query<VisualElement>(className: "slot").ToList();
    }
    void OnItemDropped(VisualElement element)
    {

        InventoryUIManipulated?.Invoke(element);
    }

    public void InventoryUpdated(ItemSO data, InventoryItem item)
    {

        //change to conditional based on new or stacked item
        Debug.Log(m_slots.Count);
        VisualElement slot = FindEmptySlot(m_slots);

        VisualElement draggable = new VisualElement();
        slot.Add(draggable);
        StyleSheet style = data.Style;
        if (style) draggable.styleSheets.Add(style);
        else Debug.Log("no stylesheet found");
        draggable.style.backgroundImage = new StyleBackground(data.Icon);
        draggable.style.translate = new Translate(0, 0, 0);
        draggable.style.width = slot.style.width;
        draggable.style.height = 225;
        draggable.AddToClassList("draggable");
        draggable.BringToFront();
        m_dragabbles.Add(draggable);
        var manipulator = new DragAndDropManipulator(
        draggable,
        OnItemDropped);
        draggable.AddManipulator(manipulator);
    }

    private VisualElement FindEmptySlot(List<VisualElement> slots)
    {
        Debug.Log($"Finding empty slot in {m_slots}. Count: {m_slots.Count}");

        foreach (VisualElement slot in slots)
        {
            if (slot.childCount != 0) 
            {
                Debug.Log("slot has child");
                continue;
            }

            else
            {
                Debug.Log($"Empty slot found: {slot}");
                return slot;
            }
                
        }
        Debug.Log("no empty slot found");
        return null;
    }
}

