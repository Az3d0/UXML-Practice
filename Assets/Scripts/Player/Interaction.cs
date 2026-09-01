using System;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Security;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(InputManager))]
public class Interaction : MonoBehaviour
{

    private Ray m_ray;
    private GameObject m_targetedInteractableGO;
    private Interactable m_targetedInteractable;
    [SerializeField] private InputManager m_inputManager;

    [SerializeField] private CinemachineCamera m_camera;
    [SerializeField] private GameObject m_cursor;

    [SerializeField] private float m_rayLength = 3f;

    public Action<RaycastHit> ObjectDetected;

    private void Start()
    {
        m_inputManager.m_inputActions.Player.Interact.started += OnInteract;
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
        RaycastHit2D hitinfo = Physics2D.Raycast(m_cursor.transform.position, Vector2.zero);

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