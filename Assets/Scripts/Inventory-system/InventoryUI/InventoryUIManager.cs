//using System.Collections.Generic;
//using System.Linq;
//using UnityEngine;

//public class InventoryUIManager : MonoBehaviour
//{
//    private List<InventorySlot> m_slots = new List<InventorySlot>();
//    private Dictionary<int, InventorySlot> m_reservedSlots = new Dictionary<int, InventorySlot>();
//    private List<InventorySlot> m_freeSlots = new List<InventorySlot>();
//    private List<InventorySlot> m_insertSlots = new List<InventorySlot>();


//    private InventoryItem m_selectedItem;
//    private InventorySlot m_selectedSlot;

//    private void Awake()
//    {
//        InitialiseSlots();
//    }

//    private void Start()
//    {
//        InventoryManager.Instance.OnInventoryUpdated += UpdateUI;
//    }

//    private void UpdateUI(InventoryItemDataSO data, InventoryItem item)
//    {
//        Debug.Log($"Update UI: {this}");
//        int id = data.UniqueID;
//        if (m_reservedSlots.TryGetValue(id, out InventorySlot reservedslot))
//        {
//            reservedslot.Set(item);
//        }
//        else
//        {
//            Debug.Log($"item: {item}");
//            Debug.Log($"freeslots: {m_freeSlots}");
//            if (item.Stacksize <= 1)
//            {
//                InventorySlot slot = FindEmptySlot(m_freeSlots);
//                slot.Set(item);
//            }
//            else
//            {
//                InventorySlot slot = FindOccupiedSlot(m_freeSlots, item);
//                slot.Set(item);
//            }

//        }
//    }
//    private bool CheckSlotsForSolve(List<InventorySlot> slots)
//    {
//        if (!slots.TrueForAll(CheckIfEmpty))
//        {
//            if(slots.TrueForAll(CheckIDMatch))
//            {
//                return true;
//            }
//        }
//        return false;
//    }
//    private bool CheckIfEmpty(InventorySlot slot)
//    {
//        return slot.Empty;
//    }
//    private bool CheckIDMatch(InventorySlot slot)
//    {
//        return slot.Item.ItemData.UniqueID == slot.UniqueID;
//    }
//    private void InitialiseSlots()
//    {
//        m_slots = GetComponentsInChildren<InventorySlot>().ToList();

//        foreach(InventorySlot slot in m_slots)
//        {
//            if(slot is InteractableSlot)
//            {
//                ((InteractableSlot)slot).OnSlotDown += TrySelectSlot;
//                ((InteractableSlot)slot).OnSlotUp += TryInsertSlot;

//            }

//            if (slot.SType == SlotType.Reserved)
//            {
//                m_reservedSlots.Add(slot.UniqueID, slot);
//            }
//            else if (slot.SType == SlotType.Pickup)
//            {
//                m_freeSlots.Add(slot);
//            }
//            else if (slot.SType == SlotType.Insert)
//            {
//                m_insertSlots.Add(slot);
//            }
//        }
//    }

//    private void TryInsertSlot(InventorySlot slot, InventoryItem item)
//    {

//        if (slot.Empty)
//        {
//            Debug.Log($"slot insert: {slot}, {m_selectedItem}");
//            if (m_selectedItem != null)
//            {
//                Debug.Log($"attempt to insert: {m_selectedItem}");
//                if (//slot.UniqueID == m_selectedItem.ItemData.UniqueID &&
//                    slot != m_selectedSlot)
//                {
//                    Debug.Log($"slot UniqueID: {slot.UniqueID}");
//                    slot.Set(m_selectedItem);
//                    m_selectedSlot.SetEmpty();
//                }
//            }
//            m_selectedSlot = null;
//            m_selectedItem = null;
//        }
//        else
//        {
//            Debug.Log($"slot insert and replace: {slot}, {m_selectedItem}");
//            if (m_selectedItem != null)
//            {
//                Debug.Log($"attempt to insert: {m_selectedItem}");
//                if (//slot.UniqueID == m_selectedItem.ItemData.UniqueID &&
//                    slot != m_selectedSlot)
//                {
//                    Debug.Log($"slot UniqueID: {slot.UniqueID}");
//                    slot.Set(m_selectedItem);
//                }
//                m_selectedSlot.Set(item);
//            }
//        }
//        Debug.Log($"CheckingSlots: {CheckSlotsForSolve(m_insertSlots)}");

//        if (CheckSlotsForSolve(m_insertSlots))
//        {
//            foreach (InteractableSlot s in m_insertSlots)
//            {
//                s.RevealDescription();
//                s.LockSlot(true);
//            }
//        }
//    }

//    private void TrySelectSlot(InventorySlot slot, InventoryItem item)
//    {
//        m_selectedSlot = slot;
//        m_selectedItem = item;
//        Debug.Log($"slot select: {slot}, {item}");
//    }

//    private InventorySlot FindEmptySlot(List<InventorySlot> list)
//    {
//        foreach (InventorySlot slot in list)
//        {
//            if (slot.Empty)
//            {
//                return slot;
//            }

//        }
//        return null;
//    }
//    private InventorySlot FindOccupiedSlot(List<InventorySlot> itemList, InventoryItem item)
//    {
//        foreach (InventorySlot slot in itemList)
//        {   if (slot.Empty) continue;
//            if (slot.Item.ItemData == item.ItemData)
//            {
//                return slot;
//            }
//        }
//        return null;
//    }
//}
