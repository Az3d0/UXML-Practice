using System;
using UnityEngine;

[Serializable]
public class InventoryItem
{
    public InventoryItemDataSO ItemData;
    private int m_stackSize;
    public int Stacksize => m_stackSize;


    public InventoryItem(InventoryItemDataSO itemData)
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
        m_stackSize--;
    }
}
