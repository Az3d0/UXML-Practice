using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

[RequireComponent(typeof(SpriteRenderer))]
public class Cursor : MonoBehaviour
{
    [SerializeField] private Sprite m_cursorSprite;
    private SpriteRenderer m_renderer;
    private InputSystem_Actions m_inputSystem;
    private Vector2 m_cursorPosition;

    [SerializeField] private InputHandler m_InputHandler;

    private void OnEnable()
    {
        m_renderer = GetComponent(typeof(SpriteRenderer)) as SpriteRenderer;
        m_renderer.sprite = m_cursorSprite;
    }
    void Start()
    {
        m_InputHandler.m_inputActions.Player.Look.performed += OnCursorMove;
    }

    private void OnCursorMove(InputAction.CallbackContext context)
    {
        m_cursorPosition = context.ReadValue<Vector2>();

        Vector3 adjustedCursorPosition = new Vector3(m_cursorPosition.x, m_cursorPosition.y, 1);

        transform.position = Camera.main.ScreenToWorldPoint(adjustedCursorPosition);
    }
}
