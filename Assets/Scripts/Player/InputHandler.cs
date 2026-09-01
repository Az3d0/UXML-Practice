using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour

{
public InputSystem_Actions m_inputActions;
    private void Awake()
    {
        m_inputActions = new InputSystem_Actions();
        m_inputActions.Enable();
    }

    public void EnablePlayerInput(bool state)
    {
        if(state) m_inputActions.Player.Enable();
        else m_inputActions.Player.Disable();
    }
    public void EnableMenuInput(bool state)
    {
        if (state) m_inputActions.UI.Enable();
        else m_inputActions.UI.Disable();
    }

}
