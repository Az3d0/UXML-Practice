using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(AudioSource))]
public class Cursor : MonoBehaviour
{
    [SerializeField] private Sprite m_cursorSprite;
    private SpriteRenderer m_cursor;
    private InputSystem_Actions m_inputSystem;
    private Vector2 m_cursorPosition;

    [SerializeField] private InputManager m_InputHandler;


    protected AudioSource m_audioSource;

    [SerializeField] protected Sprite m_cursorClicked;
    [SerializeField] protected AudioClip m_clickSFX;

    private void OnEnable()
    {
        m_cursor = GetComponent(typeof(SpriteRenderer)) as SpriteRenderer;
        m_cursor.sprite = m_cursorSprite;
        m_audioSource = GetComponent<AudioSource>();

    }
    void Start()
    {
        m_InputHandler.m_inputActions.Player.Look.performed += OnCursorMove;
    }

    private void OnCursorMove(InputAction.CallbackContext context)
    {
        m_cursorPosition = context.ReadValue<Vector2>();

        Vector3 adjustedCursorPosition = new Vector3(m_cursorPosition.x, m_cursorPosition.y, -5);

        transform.position = Camera.main.ScreenToWorldPoint(adjustedCursorPosition);
    }

    public void ClickCursor()
    {
        if (m_cursorClicked != null) m_cursor.sprite = m_cursorClicked;

        if (m_clickSFX != null) m_audioSource.Play();
    }
    public void ReleaseCursor()
    {
        if (m_cursorSprite != null) m_cursor.sprite = m_cursorSprite;
    }

}
