using System;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemSO", menuName = "New Item")]
public class ItemSO : ScriptableObject
{
    public string ItemName;
    public Sprite InventorySprite;
    public GameObject ItemPrefab;
    public GameObject HandPrefab;
}
