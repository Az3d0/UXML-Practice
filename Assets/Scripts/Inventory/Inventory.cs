using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;


public class Inventory : MonoBehaviour
{
    [SerializeField] private ItemSO m_testItem;
    [SerializeField] private InventoryUI m_inventoryUI;
    private List<ItemSO> m_items = new List<ItemSO>();
    private Dictionary<ItemSO, InventoryItem> m_itemDictionary = new Dictionary<ItemSO, InventoryItem>();
    public event Action<InventoryItem> OnInventoryUpdated;

    public Dictionary<ItemSO, InventoryItem> ItemDictionary => m_itemDictionary;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            OnItemPickedUp(m_testItem);
        }
    }

    private void OnEnable()
    {
        OnInventoryUpdated += m_inventoryUI.InventoryDataUpdated;
        if (m_inventoryUI != null) m_inventoryUI.InventoryUIManipulated += OnInventoryUIManipulated;
    }

    private void Start()
    {
        m_inventoryUI.SourceInventory = this;
    }
    private void OnDisable()
    {
        if (m_inventoryUI != null) m_inventoryUI.InventoryUIManipulated -= OnInventoryUIManipulated;
    }
    public void OnItemPickedUp(ItemSO itemData)
    {

        if (!TryAddToStack(itemData, m_itemDictionary))
        {
            AddNew(itemData, m_itemDictionary, m_items);
        }

    }


    private bool TryAddToStack(ItemSO itemData, Dictionary<ItemSO, InventoryItem> dictionary)
    {
        Debug.Log($"TryAddToStack {itemData}");
        if (dictionary.TryGetValue(itemData, out InventoryItem value))
        {
            value.AddToStack();
            OnInventoryUpdated?.Invoke(value);
            Debug.Log($"Item added to stack {itemData}");
            return true;
        }
        else
        {
            Debug.Log($"No existing item foundin inventory: {itemData}");
            return false;
        }
    }
    private void AddNew(ItemSO itemData, Dictionary<ItemSO, InventoryItem> dictionary, List<ItemSO> list)
    {
        m_items.Add(itemData);
        Debug.Log($"Add new item {itemData}");

        InventoryItem newItem = new InventoryItem(itemData);
        newItem.OnDestroy += OnItemDestroyed;
        m_itemDictionary.Add(itemData, newItem);
        OnInventoryUpdated?.Invoke(newItem);

    }

    private void OnItemDestroyed(InventoryItem item)
    {
        ItemSO data = item.ItemData;
        m_items.Remove(data);
        m_itemDictionary.Remove(data);
    }

    private void OnInventoryUIManipulated(VisualElement slot, VisualElement closestSlot)
    {
        Debug.Log("InventoryUIManipulated");

        if (closestSlot == null)
        {
            ItemSO data = (ItemSO)slot.dataSource;

            if (data == null)
                return;
            if (m_itemDictionary.TryGetValue(data, out InventoryItem item))
            {
                item.RemoveFromStack();
            }
            //drop into world
        }
    }
}
