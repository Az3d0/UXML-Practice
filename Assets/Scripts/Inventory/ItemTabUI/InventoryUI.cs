using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using UnityEditor.Graphs;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(PanelRenderer))]
public class InventoryUI : MonoBehaviour
{
    private PanelRenderer m_panelRenderer;

    private bool m_isReady;
    private List<VisualElement> m_dragabbles = new List<VisualElement>();
    private List<VisualElement> m_slots = new List<VisualElement>(); 

    public event Action<VisualElement> InventoryUIUpdated;

    private void OnEnable()
    {
        m_panelRenderer = GetComponent<PanelRenderer>();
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

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            ItemSO item = new ItemSO();
            InventoryUpdated(item);
        }

    }
    void OnItemDropped(VisualElement element)
    {

        InventoryUIUpdated?.Invoke(element);
    }

    public void InventoryUpdated(ItemSO item)
    {
        Debug.Log(m_slots.Count);
        VisualElement slot = FindEmptySlot(m_slots);
    }

    private VisualElement FindEmptySlot(List<VisualElement> slots)
    {
        Debug.Log("Finding empty slot");
        foreach (VisualElement slot in slots)
        {
            if (slot.childCount != 0) 
            {
                continue;
            }

            else
            {
                Debug.Log($"Empty slot found: {slot}");
                return slot;
            }
                
        }

        return null;
    }
}

