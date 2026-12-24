using System;
using System.Collections.Generic;
using UnityEditor.UIElements;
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
    private bool m_isReady = false;
    private static List<VisualElement> m_dragabbles = new List<VisualElement>();
    private static List<VisualElement> m_slots = new List<VisualElement>();
    private static Dictionary<InventoryItem, VisualElement> m_slotDictionary = new Dictionary<InventoryItem, VisualElement>();
    public event Action<VisualElement, VisualElement> InventoryUIManipulated;
    public Inventory SourceInventory;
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

        m_slots = root.Query<VisualElement>(className: "slot").ToList();

        //add prefab to slots if they are not set up yet
        foreach (VisualElement slot in m_slots)
        {
            if (slot.dataSource == null)
            {
                SetUpSlots(slot, m_slotPrefab);
                //bind variables here
            }
        }

        m_dragabbles = root.Query<VisualElement>(className: "draggable").ToList();
        foreach (VisualElement element in m_dragabbles)
        {
            var manipulator = new DragAndDropManipulator(
                    element,
                    OnItemDropped,
                    OnItemDraggedOut,
                    k_slotContainerName,
                    k_slotclassName);
            element.AddManipulator(manipulator);
        }
        m_isReady = true;

    }

    private void OnItemDraggedOut(VisualElement element)
    {
        //alert player
    }

    //m_slots not set at this point. Change it later.
    private void Update()
    {
        if (m_isReady)
        {
            Debug.Log("UI start");
            Debug.Log(m_slots.Count);
            foreach (VisualElement slot in m_slots)
            {
                BakeToScreen(slot);
            }
            m_isReady = false;
        }
    }

    //Set relative positions to absolute to avoid bugs from BringToFront modifying hierarchies
    private void BakeToScreen(VisualElement target)
    {
        Vector2 slotCenterWorld = target.worldBound.center;
        Vector2 itemSize = new Vector2(target.resolvedStyle.width, target.resolvedStyle.height);

        Vector2 desiredWorld = slotCenterWorld - (itemSize * 0.5f);
        Vector2 desiredLocal = target.parent.WorldToLocal(desiredWorld);

        target.style.position = Position.Absolute;

 
        Debug.Log($"baking element to screen: {desiredLocal}");
        target.style.left = desiredLocal.x;
        target.style.top = desiredLocal.y;
        target.style.width = itemSize.x;
        target.style.height = itemSize.y;
    }

    void OnItemDropped(VisualElement target, VisualElement slot)
    {
        Debug.Log("item dropped");
        InventoryUIManipulated?.Invoke(target, slot);

        //swapping logic in development
        //if (slot == null || target == null) return;

        //if (target.parent.parent.dataSource != null && slot.parent.dataSource != null)
        //{
        //    SwapSlots(target, slot);
        //}


    }


    //swap logic in development
    private void SwapSlots(VisualElement target, VisualElement slot)
    {
        //swap slot data
        VisualElement targetSlot = target.parent.parent;

        SourceInventory.ItemDictionary.TryGetValue((ItemSO)targetSlot.dataSource,
            out InventoryItem targetItem);
        SourceInventory.ItemDictionary.TryGetValue((ItemSO)slot.dataSource,
            out InventoryItem slotItem);

        SetSlot(targetItem, slot);
        SetSlot(slotItem, targetSlot);
    }

    public void InventoryDataUpdated(InventoryItem item)
    {
        Debug.Log($"updating inventory: {item}");
        if (m_slotDictionary.TryGetValue(item, out VisualElement slot))
        {
            UpdateStackAtSlot(item, slot);
        }
        else
        {
            SetSlot(item, FindEmptySlot(m_slots));
        }
    }

    private void SetSlot(InventoryItem item, VisualElement slot)
    {
        //bind on runtime to replace other method. Use hybrid method with types in UI editor
        ItemSO data = item.ItemData;
        slot.dataSource = data;

        Label stack = slot.Query<Label>(className: "item-stack-label");
        VisualElement draggable = slot.Query<VisualElement>(className: "draggable");

        stack.text = item.Stacksize.ToString();

        draggable.style.backgroundImage = new StyleBackground(data.Icon);

        if (!m_slotDictionary.ContainsKey(item))
        {
            m_slotDictionary.Add(item, slot);
        }
        else
        {
            m_slotDictionary.TryGetValue(item, out VisualElement s);
            s = slot;
        }

        //look into binding, this currently does not autoupdate
        //stack?.SetBinding("text", new DataBinding()
        //{
        //    dataSource = item.Stacksize,
        //    bindingMode = BindingMode.ToTarget
        //});
    }
    private void UpdateStackAtSlot(InventoryItem item, VisualElement slot)
    {
        Label stack = slot.Query<Label>(className: "item-stack-label");
        stack.text = item.Stacksize.ToString(); 
    }
    private VisualElement SetUpSlots(VisualElement slot, VisualTreeAsset prefab)
    {
        VisualElement slotPrefab = prefab.CloneTree();

        slot.Add(slotPrefab);
        slotPrefab.style.width = slot.style.width;
        slotPrefab.style.height = 225;
        slotPrefab.BringToFront();

        return slot;
    }

    private VisualElement FindEmptySlot(List<VisualElement> slots)
    {
        Debug.Log($"Finding empty slot in {m_slots}. Count: {m_slots.Count}");

        foreach (VisualElement slot in slots)
        {
            if (slot.dataSource != null) 
            {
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

