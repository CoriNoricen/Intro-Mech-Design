using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Manager : MonoBehaviour
{
    public static event Action<GameObject> OnSpawned;
    public static event Action<string[], string[]> ChangeScene;
    public static event Action QuitGame;

    protected AudioSource m_AudioSource;
    protected AudioClip[] m_AudioClips;

    private void Start()
    {
        m_AudioClips = Resources.LoadAll<AudioClip>("Menu");
        OnSpawned?.Invoke(gameObject);
    }

    public static IEnumerator InvokeChangeScene(string[] addedScene, string[] removedScene)
    {
        yield return new WaitForSecondsRealtime(1);
        ChangeScene?.Invoke(addedScene, removedScene);
    }

    public static IEnumerator InvokeQuitGame()
    {
        yield return new WaitForSecondsRealtime(1);
        QuitGame?.Invoke();
    }
}
