using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Manager : MonoBehaviour
{
    public static event Action<GameObject> OnSpawned;
    public static event Action<string[], string[]> ChangeScene;
    public static event Action QuitGame;

    protected void InvokeChangeScene(string[] addedScene, string[] removedScene)
    {
        ChangeScene?.Invoke(addedScene, removedScene);
    }

    protected void InvokeQuitGame()
    {
        QuitGame?.Invoke();
    }
}
