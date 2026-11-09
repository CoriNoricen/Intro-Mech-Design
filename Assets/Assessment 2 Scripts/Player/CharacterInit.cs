using System;
using System.Collections;
using UnityEngine;

public class CharacterInit : MonoBehaviour
{
    public static event Action<GameObject> OnPlayerSpawned;
    protected static PlayerJuiceController m_PlayerJuiceController;

    private void Awake()
    {
        m_PlayerJuiceController = GetComponentInChildren<PlayerJuiceController>();
        Debug.Log(m_PlayerJuiceController);
    }

    public void init()
    {
        OnPlayerSpawned?.Invoke(gameObject);
    }
}
