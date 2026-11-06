using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MasterManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SceneManager.LoadScene("Main Menu Scene", LoadSceneMode.Additive);

        Manager.OnSpawned += Handle_ObjectSpawned;
        Manager.ChangeScene += Handle_ChangeScene;
        Manager.QuitGame += Handle_QuitGame;
    }

    private void OnDestroy()
    {
        Manager.OnSpawned -= Handle_ObjectSpawned;
        Manager.ChangeScene -= Handle_ChangeScene;
        Manager.QuitGame -= Handle_QuitGame;
    }

    private void Handle_ObjectSpawned(GameObject go)
    {

    }

    private void Handle_ChangeScene(string[] addedScene, string[] removedScene)
    {
        foreach (string scene in addedScene)
            SceneManager.LoadScene(scene, LoadSceneMode.Additive);
        foreach (string scene in removedScene)
            SceneManager.UnloadSceneAsync(scene, UnloadSceneOptions.None);
    }

    private void Handle_QuitGame()
    {
        //quit
    }
}
