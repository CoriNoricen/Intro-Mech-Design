using Unity.VectorGraphics;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    [SerializeField] private GameObject m_PlayerPrefab;
    private GameObject m_PlayerRef;

    [SerializeField] private GameObject m_CameraPrefab;
    private GameObject m_CameraRef;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_PlayerRef = Instantiate(m_PlayerPrefab, EntityHealth.m_RespawnLocation, Quaternion.identity);
        m_PlayerRef.GetComponent<CharacterInit>().init();

        Vector3 camPos = new Vector3(EntityHealth.m_RespawnLocation.x, EntityHealth.m_RespawnLocation.y, -10);
        m_CameraRef = Instantiate(m_CameraPrefab, camPos, Quaternion.identity);
    }
}
