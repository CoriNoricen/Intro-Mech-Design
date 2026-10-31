using UnityEngine;

public class CameraTracker : MonoBehaviour
{
    private GameObject m_PlayerRef;

    private void Awake()
    {
        m_PlayerRef = GameObject.FindGameObjectWithTag("Player");
    }

    private void FixedUpdate()
    {
        if (m_PlayerRef == null) return;

        gameObject.transform.position = new Vector3(
            Mathf.Lerp(gameObject.transform.position.x, m_PlayerRef.transform.position.x, Time.deltaTime * 3),
            Mathf.Lerp(gameObject.transform.position.y, m_PlayerRef.transform.position.y + 4, Time.deltaTime * 3), -10);
    }
}
