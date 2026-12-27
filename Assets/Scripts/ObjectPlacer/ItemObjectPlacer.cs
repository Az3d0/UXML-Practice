using System;
using UnityEditor;
using UnityEngine;
using static UnityEditor.PlayerSettings;

public class ItemObjectPlacer : MonoBehaviour
{

    [SerializeField] private InventoryUI m_inventoryUI;
    [SerializeField] private ItemSO m_item;
    private GameObject m_indicatorGO;
    private Vector2 m_pointerPosition;

    private void OnEnable()
    {
        m_inventoryUI.OnItemDraggedOut += CreateIndicatorObject;
        m_inventoryUI.OnItemDroppedOut += CreatePlacedObject;
        m_inventoryUI.OnItemDraggedIn += DestroyIndicatorObject;
    }

    private void DestroyIndicatorObject(ItemSO sO)
    {
        DestroyImmediate(m_indicatorGO, true);
    }

    private void Update()
    {
        m_pointerPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        if (!m_indicatorGO)
            return;
        DragObject(m_indicatorGO, m_pointerPosition);

    }
    void CreateIndicatorObject(ItemSO data)
    {
        if (m_indicatorGO)
            return;
        GameObject go = data.IndicatorPrefab;
        if (go.TryGetComponent(out IndicatorObject obj))
        {
            m_indicatorGO = Instantiate(go, m_pointerPosition, Quaternion.identity);
        }
    }

    void CreatePlacedObject(ItemSO data)
    {
        if (m_indicatorGO.GetComponent<IndicatorObject>().PlacableState == PlaceState.placable)
        {
            GameObject prefab = data.PlacablePrefab;
            var instance = Instantiate(prefab, m_pointerPosition, Quaternion.identity);
        }

        if (!m_indicatorGO)
            return;
        DestroyImmediate(m_indicatorGO, true);
        m_indicatorGO = null;

    }
    void DragObject(GameObject go, Vector3 position)
    {
        go.transform.position = position;
    }
}
