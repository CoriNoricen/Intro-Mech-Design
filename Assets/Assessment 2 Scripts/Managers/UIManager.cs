using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject[] m_Menus;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CharacterInit.OnPlayerSpawned += Handle_FoundPlayer;
        LevelManager.OnLevelInstantiated += Handle_FoundLevel;
    }

    private void OnDestroy()
    {
        CharacterInit.OnPlayerSpawned -= Handle_FoundPlayer;
    }

    private void Handle_FoundPlayer(GameObject player)
    {
        Scene scene = SceneManager.GetSceneByName("UI Scene");
        SceneManager.SetActiveScene(scene);

        GameObject menu = Instantiate(m_Menus[0]);
        if (menu.TryGetComponent<PlayerUI>(out var playerUI))
        {
            playerUI.SetHeartsInUI(player.GetComponent<HealthComponent>());
        }
    }

    private void Handle_FoundLevel(GameObject level)
    {
        Scene scene = SceneManager.GetSceneByName("UI Scene");
        SceneManager.SetActiveScene(scene);

        GameObject menu = Instantiate(m_Menus[1]);
    }
}
