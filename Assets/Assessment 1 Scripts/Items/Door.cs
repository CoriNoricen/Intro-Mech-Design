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
        m_IsOpen = true;

        //true means open left, false means open right
        direction = interactor.transform.position.x > gameObject.transform.position.x ? true : false;

        m_Door.GetComponent<BoxCollider2D>().enabled = false;

        //play animation here
        //temp code placed instead
        m_Door.GetComponent<SpriteRenderer>().color = Color.green;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!m_IsOpen) return;
        m_IsOpen = false;

        m_Door.GetComponent<BoxCollider2D>().enabled = true;

        //play animation here
        //temp code placed instead
        m_Door.GetComponent<SpriteRenderer>().color = Color.red;
    }

    //USE ANIMATION INSTEAD 
    //OPEN ANIMATION PLAYS ON HITTING E, CLOSING UPON LEAVING CIRCLE
    //private IEnumerator C_OpenAndClose()
    //{
    //    float t = 0.0f;
    //    float distance = m_Door.transform.position.x + (m_IsOpen ? 0.75f : -0.75f);
    //    float scale = m_IsOpen ? 1.5f : 0.5f;

    //    //allow player to walk through/not walk through
    //    m_Door.GetComponent<BoxCollider2D>().enabled = !m_IsOpen;

    //    //m_OpeningTime here represents seconds
    //    while (t <= m_OpeningTime)
    //    {
    //        t += Time.deltaTime;
    //        //change position
    //        m_Door.transform.position = new Vector3(
    //            Mathf.Lerp(m_Door.transform.position.x, distance, t / m_OpeningTime),
    //            m_Door.transform.position.y, m_Door.transform.position.z);
    //        //change scale
    //        m_Door.transform.localScale = new Vector3(
    //            Mathf.Lerp(m_Door.transform.localScale.x, scale, t / m_OpeningTime),
    //            m_Door.transform.localScale.y, m_Door.transform.localScale.z);

    //        yield return null;
    //    }
    //}
}
