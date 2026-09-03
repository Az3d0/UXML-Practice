using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

[RequireComponent(typeof(Image))]
[RequireComponent(typeof(AudioSource))]
public class Cursor : MonoBehaviour
{
    private Image m_cursorImage;
    private Vector2 m_cursorPosition;
    private float m_cursorDepth;
    [SerializeField] private InputManager m_InputHandler;


    protected AudioSource m_audioSource;
    [SerializeField] private Sprite m_spriteDefault;
    [SerializeField] private Sprite m_spriteHover;

    [SerializeField] protected Sprite m_spriteClicked;
    [SerializeField] protected AudioClip m_clickSFX;

    private void OnEnable()
    {

        m_cursorImage = GetComponent<Image>();
        m_cursorImage.sprite = m_spriteDefault;
        m_audioSource = GetComponent<AudioSource>();
        m_cursorDepth = transform.position.z;

    }
    void Start()
    {
        m_InputHandler.m_inputActions.Player.Look.performed += OnCursorMove;
        m_InputHandler.m_inputActions.Player.Action.started += OnClickCursor;
        m_InputHandler.m_inputActions.Player.Action.canceled += OnReleaseCursor;

    }

    private void OnClickCursor(InputAction.CallbackContext context)
    {
        if (m_spriteClicked != null) UpdateCursorState(ClickState.Clicked);

        if (m_clickSFX != null) m_audioSource.Play();
    }

    private void OnReleaseCursor(InputAction.CallbackContext context)
    {
        if (m_spriteDefault != null) UpdateCursorState(ClickState.Default);
    }

    private void OnCursorMove(InputAction.CallbackContext context)
    {
        m_cursorPosition = context.ReadValue<Vector2>();

        Vector3 adjustedCursorPosition = new Vector3(m_cursorPosition.x, m_cursorPosition.y, m_cursorDepth);

        transform.position = Camera.main.ScreenToWorldPoint(adjustedCursorPosition);
    }

    public enum ClickState
    {
        Default,
        Clicked,
        Hover
    }


    public void UpdateCursorState(ClickState state)
    {
        switch (state)
        {
            case ClickState.Default:
                m_cursorImage.sprite = m_spriteDefault;
                break;
            case ClickState.Hover:
                m_cursorImage.sprite = m_spriteClicked;
                break;
            case ClickState.Clicked:
                m_cursorImage.sprite = m_spriteClicked;
                break;

        }
    }

    private void OnGUI()
    {
        m_cursorDepth = transform.position.z;
    }

}
