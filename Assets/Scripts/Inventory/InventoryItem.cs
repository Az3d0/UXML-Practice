using System;
using UnityEngine;

[Serializable]
public class InventoryItem
{
    public ItemSO ItemData;
    private int m_stackSize;
    public int Stacksize => m_stackSize;
    public event Action<InventoryItem> OnDestroy;
    public string StackSizeString => m_stackSize.ToString();
    public InventoryItem(ItemSO itemData)
    {
        ItemData = itemData;
        AddToStack();
    }
    public void AddToStack()
    {
        m_stackSize = m_stackSize + ItemData.Amount;
    }

    public void RemoveFromStack()
    {
        Debug.Log($"Removing from stack:{this}, new number: {m_stackSize}");
        m_stackSize--;
        if(m_stackSize <= 0)
        {
            OnDestroy?.Invoke(this);
        }
    }
}
