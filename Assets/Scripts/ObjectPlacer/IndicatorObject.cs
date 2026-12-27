using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Collider2D))]


public class IndicatorObject : MonoBehaviour
{
    SpriteRenderer m_spriteRender;
    private PlaceState m_placeState;
    Collider2D m_collider;

    public PlaceState PlacableState => m_placeState;
    private void Awake()
    {
        m_spriteRender = GetComponent<SpriteRenderer>();
        m_collider = GetComponent<Collider2D>();
        m_collider.isTrigger = true;
        SetPlacableState(PlaceState.placable);
}



public void SetPlacableState(PlaceState state)
    {
        m_placeState = state;
        switch (state)
        {
            //basic logic for testing
            case PlaceState.unable:
                m_spriteRender.color = Color.red;
                break;
            case PlaceState.placable:
                m_spriteRender.color = Color.blue;
                break;
            case PlaceState.placed:
                m_spriteRender.color = Color.white;
                m_collider.isTrigger = false;
                break;

        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {

        if (m_placeState != PlaceState.unable)
        {
            SetPlacableState(PlaceState.unable);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        SetPlacableState(PlaceState.placable);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if(m_placeState != PlaceState.placed)
        {
            gameObject.transform.position = eventData.position;
        }
    }
}

public enum PlaceState
{
    unable,
    placable,
    placed
}
