using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject[] m_Menus;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CharacterInit.OnPlayerSpawned += Handle_FoundPlayer;
        //do same with level
    }

    private void OnDestroy()
    {
        CharacterInit.OnPlayerSpawned -= Handle_FoundPlayer;
    }

    private void Handle_FoundPlayer(GameObject player)
    {
        GameObject menu = Instantiate(m_Menus[0]);
        if (menu.TryGetComponent<PlayerUI>(out var playerUI))
        {
            playerUI.SetHeartsInUI(player.GetComponent<HealthComponent>());
        }
    }

    //private IEnumerator C_FindLevel()
    //{
    //    while (m_Level != null)
    //    {
    //        //m_Level = GameObject.FindFirstObjectByType<LevelInit>().gameObject;
    //        yield return null;
    //    }

    //    Instantiate(m_Menus[1]);
    //}
}
