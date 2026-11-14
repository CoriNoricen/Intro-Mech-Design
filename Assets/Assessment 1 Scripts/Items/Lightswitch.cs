using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Lightswitch : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject m_Bulb;
    [SerializeField] private AudioClip m_SoundEffect;

    public void Interact(GameObject interactor)
    {
        Camera.main.GetComponent<AudioSource>().PlayOneShot(m_SoundEffect);
        m_Bulb.SetActive(true);
    }
}
