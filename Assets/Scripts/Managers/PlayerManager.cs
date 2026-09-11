using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

    }

    private void Start()
    {
        
    }
    /// <summary>
    /// /Not needed for now
    /// </summary>

    //public void TryUpdatePlayer(object obj)
    //{
    //    if (obj.GetType() == typeof(GameObject))
    //    {
    //        if (((GameObject)obj).TryGetComponent(out InputHandler inputHandler))
    //        {
    //            if (m_enabledPlayer != null)
    //            {
    //                m_dormantPlayer = m_enabledPlayer;
    //                m_enabledPlayer.GetComponent<InputHandler>().EnablePlayerInput(false);
    //            }

    //            m_enabledPlayer = inputHandler.gameObject;
    //            inputHandler.EnablePlayerInput(true);
    //            Debug.Log($"New player enabled: {m_enabledPlayer.name}");

    //        }
    //        else
    //        {
    //            Debug.LogWarning("TryUpdatePlayer failed: no InputHandler component attached to GameObject");
    //        }
    //    }
    //    else
    //    {
    //        Debug.LogWarning("TryUpdatePlayer failed: no relevant data parsed");
    //    }
    //}
}