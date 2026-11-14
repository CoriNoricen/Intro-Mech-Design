using UnityEngine;

public class CameraTracker : MonoBehaviour
{
    private GameObject m_PlayerRef;
    private Rigidbody2D m_RB;
    public float m_PlayerHeight = 4;
    [SerializeField] private float m_PlayerLookModifier = 1.4f;

    private void Awake()
    {
        m_PlayerRef = GameObject.FindGameObjectWithTag("Player");
        m_RB = m_PlayerRef.GetComponent<Rigidbody2D>();
    }

    public Vector3 FindPlayerPos()
    {
        return new Vector3(m_PlayerRef.transform.position.x, m_PlayerRef.transform.position.y + m_PlayerHeight, m_PlayerRef.transform.position.z);
    }

    private void FixedUpdate()
    {
        if (m_PlayerRef == null) return;

        gameObject.transform.position = new Vector3(
            Mathf.Lerp(gameObject.transform.position.x, m_PlayerRef.transform.position.x + (m_PlayerLookModifier * m_RB.linearVelocityX ), Time.deltaTime * 2),
            Mathf.Lerp(gameObject.transform.position.y, m_PlayerRef.transform.position.y + m_PlayerHeight, Time.deltaTime * 3), -10);
    }
}
