using System;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CanvasGroup))]
public class InteractableSlot : InventorySlot, IPointerDownHandler, IPointerUpHandler, IBeginDragHandler, IEndDragHandler, IDragHandler, IDropHandler
{

    public event Action<InventorySlot, InventoryItem> OnSlotDown;
    public event Action<InventorySlot, InventoryItem> OnSlotUp;
    private DragDrop m_dragdrop;
    private CanvasGroup m_canvasGroup;

    private bool m_isLocked = false;
    protected override void Awake()
    {
        base.Awake();
        m_canvasGroup = GetComponent<CanvasGroup>();
    }
    private void Start()
    {
        if (m_icon.gameObject.TryGetComponent<DragDrop>(out DragDrop dd))
        {
            m_dragdrop = dd;
        }
    }

    public void LockSlot(bool lockState)
    {
        m_isLocked = lockState;
    }
    public void OnPointerDown(PointerEventData eventData)
    {
        Debug.Log($"pointer down {this.name}");

        if (m_isLocked) return;
        OnSlotDown?.Invoke(this, m_item);
    }

    public void OnPointerUp(PointerEventData eventData)
    {


    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (m_isLocked) return;

        m_canvasGroup.blocksRaycasts = false;
        if (m_dragdrop && m_item != null)
        {
            m_dragdrop.OnBeginDrag(eventData);
        }
        Debug.Log("begin Drag");
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (m_isLocked) return;

        if (m_dragdrop && m_item != null)
        {
            m_dragdrop.OnDrag(eventData);
        }

    }


    public void OnEndDrag(PointerEventData eventData)
    {
        if (m_isLocked) return;

        Debug.Log("end Drag");
        m_canvasGroup.blocksRaycasts = true;
        if (m_dragdrop)
        {
            m_dragdrop.OnEndDrag(eventData);
        }
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (m_isLocked) return;

        OnSlotUp?.Invoke(this, m_item);
        Debug.Log($"Dropped {name}");
    }
}
