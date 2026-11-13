using Unity.VisualScripting;
using UnityEngine;

public class WellExit : MonoBehaviour
{
    private Well m_Well;

    private void Awake()
    {
        m_Well = transform.root.GetComponent<Well>();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!m_Well.m_ShowText)
        {
            m_Well.m_ShowText = true;

            if (m_Well.m_SignUI == null)
                m_Well.m_SignUI = FindFirstObjectByType<SignUI>();
            m_Well.m_SignUI.SetTransparent(true);
        }
    }
}
