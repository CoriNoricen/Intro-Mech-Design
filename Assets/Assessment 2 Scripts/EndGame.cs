using UnityEngine;

public class EndGame : MonoBehaviour, IInteractable
{
    [SerializeField] private string[] m_AddedScenes = { "Win Scene" };
    private string[] m_RemovedScenes = { "Level Scene", "Player Scene", "UI Scene" };

    [SerializeField] private AudioClip m_SoundEffect;

    public void Interact(GameObject interactor)
    {
        Camera.main.GetComponent<AudioSource>().PlayOneShot(m_SoundEffect);
        StartCoroutine(Manager.InvokeChangeScene(m_AddedScenes, m_RemovedScenes));

        interactor.GetComponent<HealthComponent>().SetRespawnPoint(new Vector3(0, 1, 0));
    }
}
