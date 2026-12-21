using System;
using UnityEngine;
using UnityEngine.UIElements;

[CreateAssetMenu(fileName = "ItemSO", menuName = "New Item")]
public class ItemSO : ScriptableObject
{
    [SerializeField] protected string m_name;
    [SerializeField] protected Sprite m_icon;
    [SerializeField] protected GameObject m_prefab;
    [SerializeField] protected string m_description;
    [SerializeField] protected int m_amount;
    [SerializeField] protected int m_uniqueID;
    [SerializeField] protected StyleSheet m_style;

    public StyleSheet Style=>m_style;
    public string Name => m_name;
    public Sprite Icon => m_icon;
    public GameObject Prefab => m_prefab;
    public string Description => m_description;

    public int Amount => m_amount;
    public int UniqueID => m_uniqueID;
}
