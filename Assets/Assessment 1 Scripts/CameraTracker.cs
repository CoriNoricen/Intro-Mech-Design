using UnityEngine;

public class CameraTracker : MonoBehaviour
{
    private GameObject m_PlayerRef;
    [SerializeField] private float m_PlayerHeight = 4;

    private void Awake()
    {
        m_PlayerRef = GameObject.FindGameObjectWithTag("Player");
    }

    public Vector3 FindPlayerPos()
    {
        return new Vector3(m_PlayerRef.transform.position.x, m_PlayerRef.transform.position.y + m_PlayerHeight, m_PlayerRef.transform.position.z);
    }

    private void FixedUpdate()
    {
        if (m_PlayerRef == null) return;

        gameObject.transform.position = new Vector3(
            Mathf.Lerp(gameObject.transform.position.x, m_PlayerRef.transform.position.x, Time.deltaTime * 3),
            Mathf.Lerp(gameObject.transform.position.y, m_PlayerRef.transform.position.y + m_PlayerHeight, Time.deltaTime * 3), -10);
    }
}
