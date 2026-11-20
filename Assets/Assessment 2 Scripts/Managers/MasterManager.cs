using Unity.VectorGraphics;
using UnityEditor;
using UnityEngine;
using UnityEngine.Assertions.Must;
using UnityEngine.SceneManagement;

public class MasterManager : MonoBehaviour
{
    [SerializeField] private AudioSource m_AudioSource;
    private AudioClip[] m_AudioClips;
    private string m_AudioClip;

    private void Awake()
    {
        m_AudioClips = Resources.LoadAll<AudioClip>("Music");
    }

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
        switch (go.scene.name)
        {
            case "Main Menu Scene":
                m_AudioClip = "A Lady (inst)";
                break;
            case "Win Scene":
                m_AudioClip = "&";
                break;
            case "Lose Scene":
                m_AudioClip = "A Lady";
                break;
            case "Secret Scene":
                m_AudioClip = "Fate of the Stars";
                break;
            default:
                break;
        }

        m_AudioSource.Stop();
        foreach (AudioClip ac in m_AudioClips)
        {
            if (ac.name == m_AudioClip)
            {
                m_AudioSource.PlayOneShot(ac);
                return;
            }
        }
    }

    private void Handle_ChangeScene(string[] addedScene, string[] removedScene)
    {
        m_AudioSource.Stop();
        foreach (string scene in removedScene)
            SceneManager.UnloadSceneAsync(scene, UnloadSceneOptions.None);
        foreach (string scene in addedScene)
            SceneManager.LoadScene(scene, LoadSceneMode.Additive);
    }

    private void Handle_QuitGame()
    {
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif    
    }
}
