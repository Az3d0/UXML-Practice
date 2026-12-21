using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using static CollectibleItemSO;

public class InventorySlot : MonoBehaviour
{
    [SerializeField] private SlotType m_slotType;
    public SlotType SType => m_slotType;

    [SerializeField] private int m_uniqueID;
    public int UniqueID => m_uniqueID;
    [SerializeField] protected Image m_icon;
    [SerializeField] private TextMeshProUGUI m_name;
    [SerializeField] private TextMeshProUGUI m_stackLabel;
    [SerializeField] private TextMeshProUGUI m_description;
    public Image Icon => m_icon;
    protected InventoryItemDataSO m_data;
    protected InventoryItem m_item;
    public InventoryItem Item => m_item;
    protected bool m_empty;
    public bool Empty => m_empty;

    protected virtual void Awake()
    {
        if (m_item == null)
        {
            SetEmpty();
        }
    }
    public void Set(InventoryItem item)
    {
        if (item == null) return;

        m_item = item;
        m_data = item.ItemData;
        if (m_icon) m_icon.sprite = m_data.Icon; m_icon.enabled = true;
        if (m_name) m_name.text = m_data.Name;
        if (m_stackLabel) m_stackLabel.text = item.Stacksize.ToString();

        m_empty = false;
        Debug.Log($"empty state: {Empty}");

    }

    public void RevealDescription()
    {
        if (m_description) m_description.text = m_data.Description;
    }
    public void SetEmpty()
    {
        Debug.Log($"Setting slot empty: {name}");
        m_item = null;
        m_data = null;
        if (m_icon) m_icon.sprite = null; m_icon.enabled = false;
        if (m_name) m_name.text = null;
        if (m_stackLabel) m_stackLabel.text = null;
        m_empty = true;
        Debug.Log($"empty state: {Empty}");

    }
}

[Serializable]
public enum SlotType
{
    Flexible,
    Pickup,
    Insert,
    Reserved
}