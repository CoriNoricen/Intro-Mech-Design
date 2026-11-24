using System;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static event Action<GameObject> OnLevelInstantiated;

    private void Awake()
    {
        SecretItem.m_NumActivated = 0;
        SecretItem.m_TotalNum = 0;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        OnLevelInstantiated?.Invoke(gameObject);
    }
}
