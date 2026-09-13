using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(PanelRenderer))]
public class InventoryUI : MonoBehaviour
{
    private PanelRenderer m_panelRenderer;

    private bool m_isReady;
    private List<VisualElement> m_dragabbles = new List<VisualElement>();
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
        VisualElement root = rootElement;
        m_dragabbles = root.Query<VisualElement>(className: "draggable").ToList();

        foreach (VisualElement element in m_dragabbles)
        {
            var manipulator = new DragAndDropManipulator(
                    element,
                    OnItemDropped);
            element.AddManipulator(manipulator);
        }

    }

    void OnItemDropped(VisualElement element)
    {
        InventoryUIUpdated?.Invoke(element);
    }
}

