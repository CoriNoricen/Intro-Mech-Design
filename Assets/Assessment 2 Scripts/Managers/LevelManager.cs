using System;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static event Action<GameObject> OnLevelInstantiated;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        OnLevelInstantiated?.Invoke(gameObject);
    }
}
