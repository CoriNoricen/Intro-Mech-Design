using System.Runtime.CompilerServices;
using UnityEngine;

public class Signpost : MonoBehaviour, IInteractable
{
    [SerializeField] private string m_SignLine;
    public bool m_ShowText = true;

    public SignUI m_SignUI;
    private Animator m_Animator;

    private void Awake()
    {
        m_Animator = GetComponent<Animator>();
    }

    public void Interact(GameObject interactor)
    {
        m_Animator.Play(0);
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
