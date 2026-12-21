using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;


public class Inventory : MonoBehaviour
{
    [SerializeField] private GameObject m_inventoryUIPrefab;
    /// <summary>
    /// only used for testing
    /// </summary>
    [SerializeField] private ItemSO m_testItem;
    private InventoryUI m_inventoryUI;
    private List<ItemSO> m_items = new List<ItemSO>();
    private Dictionary<ItemSO, InventoryItem> m_itemDictionary = new Dictionary<ItemSO, InventoryItem>();
    public event Action<ItemSO, InventoryItem> OnInventoryUpdated;


    private void Update()
    {

        if (Input.GetKeyDown(KeyCode.Space))
        {
            OnItemPickedUp(m_testItem);
        }
    }

    private void OnEnable()
    {
        m_inventoryUI = InitiateInventoryUI(m_inventoryUIPrefab);
        OnInventoryUpdated += m_inventoryUI.InventoryUpdated;

        if (m_inventoryUI != null) m_inventoryUI.InventoryUIManipulated += OnInventoryUIManipulated;
    }

    private void OnDisable()
    {
        if(m_inventoryUI) Destroy(m_inventoryUI);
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
            OnInventoryUpdated?.Invoke(itemData, value);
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
        m_itemDictionary.Add(itemData, newItem);
        OnInventoryUpdated?.Invoke(itemData, newItem);

    }
    private void OnInventoryUIManipulated(VisualElement element)
    {
        Debug.Log("UI");
    }

    private InventoryUI InitiateInventoryUI(GameObject go)
    {
        if (go == null)
        {
            Debug.LogWarning($"No Inventory Prefab found on {gameObject}");
            return null;
        }
        Instantiate(go);

        if (go.TryGetComponent(out InventoryUI inventoryUI))
        {
            Debug.Log("Inventory Instantiated");
            return inventoryUI;
        }
        else
        {
            Destroy(go);
            Debug.LogWarning($"No InventoryUI attached to prefab found on {gameObject}");
            return null;
        }
    }
}
