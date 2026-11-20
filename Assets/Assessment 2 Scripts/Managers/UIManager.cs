using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject[] m_Menus;
    private static GameObject[] m_InitialisedMenus;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_InitialisedMenus = new GameObject[m_Menus.Length];

        CharacterInit.OnPlayerSpawned += Handle_FoundPlayer;
        LevelManager.OnLevelInstantiated += Handle_FoundLevel;
    }

    private void OnDestroy()
    {
        m_InitialisedMenus = new GameObject[m_Menus.Length];
        CharacterInit.OnPlayerSpawned -= Handle_FoundPlayer;
    }

    private void Handle_FoundPlayer(GameObject player)
    {
        Scene scene = SceneManager.GetSceneByName("UI Scene");
        SceneManager.SetActiveScene(scene);

        if (m_InitialisedMenus[0] == null)
        {
            m_InitialisedMenus[0] = Instantiate(m_Menus[0]);
            if (m_InitialisedMenus[0].TryGetComponent<PlayerUI>(out var playerUI))
            {
                playerUI.SetHeartsInUI(player.GetComponent<HealthComponent>());
            }
        }
    }

    private void Handle_FoundLevel(GameObject level)
    {
        Scene scene = SceneManager.GetSceneByName("UI Scene");
        SceneManager.SetActiveScene(scene);

        if (m_InitialisedMenus[1] == null)
        {
            m_InitialisedMenus[1] = Instantiate(m_Menus[1]);
        }
    }
}
