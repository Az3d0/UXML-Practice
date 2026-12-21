using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(CanvasGroup))]

public class DragDrop : MonoBehaviour //, IPointerDownHandler, IBeginDragHandler, IEndDragHandler, IDragHandler, IDropHandler
{
    public Canvas m_canvas;
    public RectTransform m_rectTransform;
    public CanvasGroup m_canvasGroup;

    private void Awake()
    {
        m_rectTransform = GetComponent<RectTransform>();
        m_canvasGroup = GetComponent<CanvasGroup>();
    }

    public void OnBeginDrag(PointerEventData ed)
    {
        m_canvasGroup.blocksRaycasts = false;

    }
    public void OnDrag(PointerEventData ed)
    {
        m_canvasGroup.blocksRaycasts = false;
        m_rectTransform.anchoredPosition += ed.delta / (m_canvas.scaleFactor * gameObject.transform.localScale.x);

    }
    public void OnEndDrag(PointerEventData ed)
    {
        m_canvasGroup.blocksRaycasts = true;
        m_rectTransform.anchoredPosition = Vector2.zero;
    }
}
