using System;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerManager : MonoBehaviour
{
    public event EventHandler<GameObject> SpawnedPlayer;

    [SerializeField] private GameObject m_PlayerPrefab;
    private GameObject m_PlayerRef;

    [SerializeField] private GameObject m_CameraPrefab;
    private GameObject m_CameraRef;

    private HealthComponent m_HealthComponent;

    private void Awake()
    {
        m_HealthComponent = m_PlayerPrefab.GetComponent<HealthComponent>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void InstantiatePlayer()
    {
        UnityEngine.SceneManagement.Scene scene = SceneManager.GetSceneByName("Player Scene");
        SceneManager.SetActiveScene(scene);

        //spawn player
        m_PlayerRef = Instantiate(m_PlayerPrefab, m_HealthComponent.GetRespawnPoint(), Quaternion.identity);
        m_PlayerRef.GetComponent<CharacterInit>().init();

        //begin background movement
        SpawnedPlayer?.Invoke(this, m_PlayerRef);

        //spawn camera
        Vector3 camPos = new Vector3(m_HealthComponent.GetRespawnPoint().x, m_HealthComponent.GetRespawnPoint().y, -10);
        m_CameraRef = Instantiate(m_CameraPrefab, camPos, Quaternion.identity);
    }
}
