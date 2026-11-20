using Unity.VisualScripting;
using UnityEngine;

public class SignpostExit : MonoBehaviour
{
    private Signpost m_Signpost;

    private void Awake()
    {
        m_Signpost = transform.root.GetComponent<Signpost>();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!m_Signpost.m_ShowText)
        {
            m_Signpost.m_ShowText = true;

            if (Signpost.m_SignUI == null)
                Signpost.m_SignUI = FindFirstObjectByType<SignUI>();
            Signpost.m_SignUI.SetTransparent(true);
        }
    }
}
