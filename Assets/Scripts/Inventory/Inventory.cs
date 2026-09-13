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
    private Action<ItemSO> m_onInventoryChanged;


    private void OnEnable()
    {
        m_inventoryUI = InitiateInventoryUI(m_inventoryUIPrefab);
        if (m_inventoryUI != null) m_inventoryUI.InventoryUIUpdated += OnInventoryUpdated;
    }

    private void Update()
    {
        //if(Input.GetKeyDown(KeyCode.Space))
        //{
        //    AddItemToInventory(m_testItem);
        //}
    }

    private void OnDisable()
    {
        if (m_inventoryUI != null) m_inventoryUI.InventoryUIUpdated -= OnInventoryUpdated;
    }
    private void OnInventoryUpdated(VisualElement element)
    {
        Debug.Log("element dropped");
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

    void AddItemToInventory(ItemSO item)
    {
        Debug.Log("Add Item to Inventory");
        m_items.Add(item);
        m_inventoryUI.InventoryUpdated(item);
    }
}
