using System;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Security;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

[RequireComponent(typeof(InputManager))]
[RequireComponent(typeof(PanelRenderer))]
public class Interaction : MonoBehaviour
{

    private Ray m_ray;
    private GameObject m_targetedInteractableGO;
    private Interactable m_targetedInteractable;
    [SerializeField] private InputManager m_inputManager;

    [SerializeField] private CinemachineCamera m_camera;

    private Cursor m_cursor;
    [SerializeField] private GameObject m_cursorGO;

    [SerializeField] private float m_rayLength = 3f;

    public Action<RaycastHit> ObjectDetected;

    private PanelRenderer m_panelRenderer;
    [SerializeField] private VisualTreeAsset m_menuUI;

    private void Awake()
    {
        m_panelRenderer = GetComponent<PanelRenderer>();
        if (m_panelRenderer.visualTreeAsset == null)
        {
            m_panelRenderer.visualTreeAsset = m_menuUI;
        }
        m_panelRenderer.enabled = false;
    }

    private void Start()
    {

        InputSystem_Actions IA = m_inputManager.m_inputActions;
        IA.Player.Interact.started += OnInteract;
        IA.Player.OpenMenu.started += OnMenu;
    }

    private void OnMenu(InputAction.CallbackContext context)
    {
        m_panelRenderer.enabled = !m_panelRenderer.enabled;
    }

    private void OnInteract(InputAction.CallbackContext context)
    {
        if (m_targetedInteractableGO != null)
        {
            m_targetedInteractable.OnHit();
        }
    }

    private void Update()
    {
        InteractionDetector();
    }

    void InteractionDetector()
    {
        RaycastHit2D hitinfo = Physics2D.Raycast(m_cursorGO.transform.position, Vector2.zero);
        if (!hitinfo) return;

        //if found
        if (hitinfo.collider.TryGetComponent(out Interactable interactable))
        {
            
            if (m_targetedInteractable != null)
            {
                m_targetedInteractable.OnTargetCancelled();
            }

            //assign currently targeted interactable
            m_targetedInteractable = interactable;
            m_targetedInteractableGO = hitinfo.collider.gameObject;

            //invoke script 
            interactable.OnTargeted();

            if (m_cursorGO.TryGetComponent<Cursor>(out Cursor cursor))
            {
                cursor.UpdateCursorState(Cursor.ClickState.Hover);
            }
            //ObjectDetected.Invoke(hitInfo);


        }
        else
        {
            //trigger cancel if applicable
            if(m_targetedInteractable != null)
            {
                m_targetedInteractable.OnTargetCancelled();
            }
            //assign null to currently target interactable
            m_targetedInteractableGO = null;
            m_targetedInteractable = null;
        }
    }

    public void EnableDebugMode(Ray ray)
    {
        Debug.DrawLine(ray.origin, ray.origin + ray.direction * m_rayLength, Color.red);
    }

}