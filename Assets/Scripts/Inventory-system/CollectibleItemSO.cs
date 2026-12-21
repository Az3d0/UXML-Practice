using System;
using UnityEngine;

[CreateAssetMenu(fileName = "CollectibleItemSO", menuName = "Scriptable Objects/CollectibleItemSO")]
public class CollectibleItemSO : InventoryItemDataSO
{
    [Header("Collectible Fields")]
    [SerializeField] private CollectibleID m_type;
    [HideInInspector] public CollectibleID Type => m_type;

    [Serializable]
    public enum CollectibleID
    {
        noID,
        a,
        b,
        c
            
    }
}
