using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Door : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject m_Door;

    private bool m_IsOpen = false;
    private bool direction;

    public void Interact(GameObject interactor)
    {
        if (m_IsOpen) return;

        //true means open left, false means open right
        direction = interactor.transform.position.x > gameObject.transform.position.x ? true : false;
        OpenAndClose();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!m_IsOpen) return;

        m_IsOpen = false;
        OpenAndClose();
    }

    private void OpenAndClose()
    {
        //sets to open or closed
        m_IsOpen = !m_IsOpen;


    }

    private IEnumerator C_OpenAndClose()
    {
        float t = 0.0f;
        float distance = m_IsOpen ? 1.5f : 0.0f;

        //number here represents seconds
        while (t <= 1)
        {
            t += Time.deltaTime;
            m_Door.transform.position = new Vector3(
                Mathf.Lerp(m_Door.transform.position.x, distance / 2, t),
                m_Door.transform.position.y, m_Door.transform.position.z);
            m_Door.transform.localScale = new Vector3(
                );

            yield return null;
        }
    }
}
