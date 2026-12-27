using UnityEditor;
using UnityEngine;
using static UnityEditor.PlayerSettings;

public class PlacableObjectFactory : MonoBehaviour
{

    [SerializeField] private InventoryUI m_inventoryUI;
    [SerializeField] private ItemSO m_item;
    private GameObject m_indicatorObj;
    private Vector2 m_pointerPosition;

    private void OnEnable()
    {
        m_inventoryUI.OnItemDraggedOut += CreateIndicatorObject;
        m_inventoryUI.OnItemDroppedOut += CreatePlacedObject;
    }
    private void Update()
    {
        m_pointerPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        if (!m_indicatorObj)
            return;
        DragObject(m_indicatorObj.gameObject, m_pointerPosition);

    }
    void CreateIndicatorObject(ItemSO data)
    {
        GameObject prefab = data.IndicatorPrefab;
        if (prefab.TryGetComponent(out IndicatorObject obj))
        {
            var instance = Instantiate(prefab, m_pointerPosition, Quaternion.identity);
        }
    }

    void CreatePlacedObject(ItemSO data)
    {
        GameObject prefab = data.PlacablePrefab;
        var instance = Instantiate(prefab, m_pointerPosition, Quaternion.identity);

        if (!m_indicatorObj)
            return;
        DestroyImmediate(m_indicatorObj, true);

    }
    void DragObject(GameObject go, Vector3 position)
    {
        go.transform.position = position;
    }
}
