using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;


public class Inventory : MonoBehaviour
{
    [SerializeField] private GameObject m_inventoryUIPrefab;
    private InventoryUI m_inventoryUI;
    private List<ItemSO> m_items = new List<ItemSO>();
    private Action<ItemSO> m_onInventoryChanged;

    private void OnEnable()
    {
        m_inventoryUI = InitiateInventoryUI(m_inventoryUIPrefab);
        if (m_inventoryUI != null) m_inventoryUI.InventoryUIUpdated += OnInventoryUpdated;
    }

    private void Start()
    {
        //create dragabbles in inventoryUI based on m_items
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
