using UnityEngine;

public class EndGame : MonoBehaviour, IInteractable
{
    private string[] m_AddedScenes = { "Win Scene" };
    private string[] m_RemovedScenes = { "Level Scene", "Player Scene", "UI Scene" };

    public void Interact(GameObject interactor)
    {
        StartCoroutine(Manager.InvokeChangeScene(m_AddedScenes, m_RemovedScenes));
    }
}
