using System;
using System.Collections;
using UnityEngine;

public class CharacterInit : MonoBehaviour
{
    protected static PlayerJuiceController m_PlayerJuiceController;

    private void Awake()
    {
        m_PlayerJuiceController = GetComponentInChildren<PlayerJuiceController>();
        Debug.Log(m_PlayerJuiceController);
    }

    public void init()
    {

    }
}
