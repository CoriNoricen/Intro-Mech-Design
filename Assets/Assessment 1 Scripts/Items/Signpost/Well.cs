using System.Runtime.CompilerServices;
using UnityEngine;

public class Well : MonoBehaviour, IInteractable
{
    [SerializeField] private string m_WellLine = "Well... that sucks. Nothing happened. You've wasted your time.";
    public bool m_ShowText = true;

    public SignUI m_SignUI;

    [SerializeField] private AudioClip m_SoundEffect;

    public void Interact(GameObject interactor)
    {
        Camera.main.GetComponent<AudioSource>().PlayOneShot(m_SoundEffect);
        if (m_ShowText)
        {
            m_ShowText = false;

            if (m_SignUI == null)
                m_SignUI = FindFirstObjectByType<SignUI>();
            m_SignUI.SetText(m_WellLine);
            m_SignUI.SetTransparent(false);
        }
    }
}
