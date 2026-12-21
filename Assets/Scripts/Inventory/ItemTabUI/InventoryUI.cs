using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(PanelRenderer))]
public class InventoryUI : MonoBehaviour
{

    const string k_draggableClassName = "draggable";
    const string k_slotContainerName = "slots-container";
    const string k_slotclassName = "slots";

    private PanelRenderer m_panelRenderer;

    [SerializeField] private VisualTreeAsset m_slotPrefab;
    private bool m_isReady;
    private static List<VisualElement> m_dragabbles = new List<VisualElement>();
    private static List<VisualElement> m_slots = new List<VisualElement>();
    private static Dictionary<ItemSO, VisualElement> m_slotDictionary = new Dictionary<ItemSO, VisualElement>();
    public event Action<VisualElement> InventoryUIManipulated;

    private void Awake()
    {
        m_panelRenderer = GetComponent<PanelRenderer>();
    }

    private void OnEnable()
    {
        m_isReady = true;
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
                    OnItemDropped,
                    k_slotContainerName,
                    k_slotclassName);
            element.AddManipulator(manipulator);
        }

        m_slots = root.Query<VisualElement>(className: "slot").ToList();
    }
    void OnItemDropped(VisualElement element, VisualElement slot)
    {
        Debug.Log($"Item dropped: {element}");
        InventoryUIManipulated?.Invoke(element);
    }

    public void InventoryUpdated(InventoryItem item)
    {
        Debug.Log($"updating inventory: {item}");
        if (m_slotDictionary.TryGetValue(item.ItemData, out VisualElement slot))
        {
            UpdateStackAtSlot(item, slot);
        }
        else
        {
            CreateNewItemInSlot(item, FindEmptySlot(m_slots));
        }
    }

    private void UpdateStackAtSlot(InventoryItem item, VisualElement slot)
    {
        Label stack = slot.Query<Label>(className: "item-stack-label");
        stack.text = item.Stacksize.ToString(); 
    }
    //replace with a prefab solution
    private void CreateNewItemInSlot(InventoryItem item, VisualElement slot)
    {
        ItemSO data = item.ItemData;
        VisualElement slotPrefab = m_slotPrefab.CloneTree();

        Label stack = slotPrefab.Query<Label>(className: "item-stack-label");
        VisualElement draggable = slotPrefab.Query<VisualElement>(className: "draggable");

        slot.Add(slotPrefab);

        stack.text = item.Stacksize.ToString();
        slotPrefab.style.width = slot.style.width;
        slotPrefab.style.height = 225;
        slotPrefab.BringToFront();

        draggable.style.backgroundImage = new StyleBackground(data.Icon);

        var manipulator = new DragAndDropManipulator(
        draggable,
        OnItemDropped);
        draggable.AddManipulator(manipulator);
        draggable.dataSource = data;
        m_dragabbles.Add(draggable);
        m_slotDictionary.Add(data, slot);
    }

    private VisualElement FindEmptySlot(List<VisualElement> slots)
    {
        Debug.Log($"Finding empty slot in {m_slots}. Count: {m_slots.Count}");

        foreach (VisualElement slot in slots)
        {
            if (slot.childCount != 0) 
            {
                Debug.Log("slot not empty");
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

