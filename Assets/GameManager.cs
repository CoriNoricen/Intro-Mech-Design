using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        //Loading Scene
        SceneManager.LoadScene(9, LoadSceneMode.Additive);

        //MenuManager
        SceneManager.LoadSceneAsync(1, LoadSceneMode.Additive);
    }

    private void InstantiatePlayer()
    {
        //player
        SceneManager.LoadScene(6, LoadSceneMode.Additive);

        //UI
        SceneManager.LoadScene(7, LoadSceneMode.Additive);
    }
}
