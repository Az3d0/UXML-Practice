using System;
using System.Collections.Generic;
using Unity.Properties;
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

    //will be needed to keep differnet inventoryUIs in sync (e.g. hotbar vs menu)
    public event Action<VisualElement, VisualElement> InventoryUIManipulated;
    public event Action<InventoryItem> OnInventoryUpdatedThroughUI;
    public event Action<ItemSO> OnItemDroppedOut;
    public event Action<ItemSO> OnItemDraggedOut;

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
                    OnItemDroppedInContainer,
                    ItemDraggedOut,
                    ItemDroppedOut,
                    k_slotContainerName,
                    k_slotclassName);
            element.AddManipulator(manipulator);
        }
        m_isReady = true;

    }

    private void ItemDroppedOut(VisualElement element)
    {
        InventoryItem item = (InventoryItem)element.dataSource;
        OnItemDroppedOut?.Invoke(item.ItemData);

    }


    private void ItemDraggedOut(VisualElement element)
    {

        //this is currently bound to nothing. Find a better way to cache the datasource from items that's independent of hierarchies
        InventoryItem item = (InventoryItem)element.dataSource;

        OnItemDraggedOut?.Invoke(item.ItemData);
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

    void OnItemDroppedInContainer(VisualElement target, VisualElement slot)
    {
        Debug.Log("item dropped");
        InventoryUIManipulated?.Invoke(target, slot);

        SwapSlotContents(target, slot);
    }


    //swap logic in development
    private void SwapSlotContents(VisualElement target, VisualElement slot)
    {

        if (slot == null)
            return;
        //is there a better way to get slot-container from target?
        VisualElement targetSlotContent = target.parent.parent;
        VisualElement newSlotContent = slot.Query<VisualElement>(className: "slot-content");

        InventoryItem targetItem = null;

        if (targetSlotContent.dataSource != null)
        {
            targetItem = (InventoryItem)targetSlotContent.dataSource;
        }

        InventoryItem slotItem = null;
        if (newSlotContent.dataSource != null)
        {
            slotItem = (InventoryItem)newSlotContent.dataSource;
        }

        SetSlot(targetItem, newSlotContent);
        SetSlot(slotItem, targetSlotContent);
    }

    public void InventoryDataUpdated(InventoryItem item)
    {
        Debug.Log($"updating inventory: {item}");
        if (!m_slotDictionary.TryGetValue(item, out VisualElement slot))
        {
            SetSlot(item, FindEmptySlot(m_slots));
        }
    }

    private void SetSlot(InventoryItem item, VisualElement slot)
    {

        VisualElement slotContent = slot.Query<VisualElement>(className: "slot-content");
        slotContent.dataSource = item;

        Label stack = slotContent.Query<Label>(className: "item-stack-label");
        VisualElement draggable = slotContent.Query<VisualElement>(className: "draggable");

        if (!m_slotDictionary.ContainsKey(item))
        {
            Debug.Log("adding new item to slot dictionary");
            m_slotDictionary.Add(item, slot);
        }
        else
        {
            Debug.Log("swapping slot in dictionary");

            m_slotDictionary.TryGetValue(item, out VisualElement s);
            s = slot;
        }

        //stacksize has to be bound in editor
        var binding = new DataBinding
        {
            dataSource = item,
            dataSourcePath = PropertyPath.FromName(nameof(item.StackSizeString)),
            bindingMode = BindingMode.ToTarget
        };
        stack.dataSource = item;
        stack?.SetBinding("text", binding);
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
            if (m_slotDictionary.ContainsValue(slot)) 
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
