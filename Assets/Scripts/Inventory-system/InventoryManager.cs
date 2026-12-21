using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{

    public static InventoryManager Instance;
    private List<InventoryItemDataSO> m_genericItemList = new List<InventoryItemDataSO>();
    private Dictionary<InventoryItemDataSO, InventoryItem> m_genericItemDictionary = new Dictionary<InventoryItemDataSO, InventoryItem>();
   
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }
    public void OnItemPickedUp(InventoryItemDataSO itemData)
    {

        if (!TryAddToStack(itemData, m_genericItemDictionary))
        {
            AddNew(itemData, m_genericItemDictionary, m_genericItemList);
        }

    }


    private bool TryAddToStack(InventoryItemDataSO itemData, Dictionary<InventoryItemDataSO, InventoryItem> dictionary)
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
    private void AddNew(InventoryItemDataSO itemData, Dictionary<InventoryItemDataSO, InventoryItem> dictionary, List<InventoryItemDataSO> list)
    {
        m_genericItemList.Add(itemData);
        Debug.Log($"Add new item {itemData}");

        InventoryItem newItem = new InventoryItem(itemData);
        m_genericItemDictionary.Add(itemData, newItem);
        OnInventoryUpdated?.Invoke(itemData, newItem);

    }

    public event Action<InventoryItemDataSO, InventoryItem> OnInventoryUpdated;

}