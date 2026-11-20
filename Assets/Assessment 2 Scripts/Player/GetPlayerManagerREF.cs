using MoveBackground_asset_test;
using System.Collections;
using UnityEngine;

public class GetPlayerManagerREF : MonoBehaviour
{
    private PlayerManager m_PlayerManager;
    private MoveBackground[] m_MB;

    private void Awake()
    {
        m_MB = FindObjectsByType<MoveBackground>(FindObjectsSortMode.None);
    }

    private IEnumerator Start()
    {
        //wait to ensure it can be found
        while (!m_PlayerManager)
        {
            yield return new WaitForEndOfFrame();
            m_PlayerManager = FindAnyObjectByType<PlayerManager>();
        }

        //initialise events
        foreach (MoveBackground mb in m_MB)
        {
            m_PlayerManager.SpawnedPlayer += mb.FindPlayerReference;
        }

        //begin instantiation to ensure event isn't missed
        m_PlayerManager.InstantiatePlayer();
    }

    private void OnDestroy()
    {
        //foreach (MoveBackground mb in m_MB)
        //{
        //    m_PlayerManager.SpawnedPlayer -= mb.FindPlayerReference;
        //}
    }
}
