using System.Runtime.CompilerServices;
using UnityEngine;

public class Signpost : MonoBehaviour, IInteractable
{
    [SerializeField] private string m_SignLine;
    public bool m_ShowText = true;

    public static SignUI m_SignUI;
    private Animator m_Animator;

    [SerializeField] private AudioClip m_SoundEffect;

    private void Awake()
    {
        m_Animator = GetComponent<Animator>();
    }

    public void Interact(GameObject interactor)
    {
        Camera.main.GetComponent<AudioSource>().PlayOneShot(m_SoundEffect);
        m_Animator.Play(0);

        //show text in UI
        if (m_ShowText)
        {
            m_ShowText = false;

            if (m_SignUI == null)
                m_SignUI = FindFirstObjectByType<SignUI>();
            m_SignUI.SetText(m_SignLine);
            m_SignUI.SetTransparent(false);
        }
    }
}
