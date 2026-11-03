using System.Collections;
using System.Linq;
using UnityEngine;

public class AssessmentOneColliderMech : MonoBehaviour
{
    private Rigidbody2D m_RB;
    private BoxCollider2D m_BC;
    private JumpStates m_JS;
    private Transform m_SRTransform;

    [SerializeField] private float m_SizeReduction = 0.6f;

    private Vector2 m_BCOriginalSize;
    private Vector2 m_BCReducedSize;

    private void Awake()
    {
        m_RB = gameObject.transform.root.GetComponent<Rigidbody2D>();
        m_BC = gameObject.transform.root.GetComponentsInChildren<BoxCollider2D>().ToArray()[1];
        m_JS = gameObject.transform.root.GetComponent<JumpStates>();
        m_SRTransform = GetComponentInChildren<SpriteRenderer>().gameObject.transform;
    }

    private void Start()
    {
        m_BCOriginalSize = m_BC.size;
        m_BCReducedSize = new Vector2(m_BC.size.x, m_BC.size.y * m_SizeReduction);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        StartCoroutine(Wait());
    }

    private IEnumerator Wait()
    {
        for (int i = 0; i < 3; i++)
            yield return new WaitForFixedUpdate();

        m_BC.size = m_BCOriginalSize;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (m_JS.m_JumpState != JumpStates.PlayerJumpState.Landed)
            m_BC.size = m_BCReducedSize;
    }

    public void JumpRising()
    {
        m_BC.size = m_BCReducedSize;
    }

    public void JumpFalling()
    {
        m_BC.size = m_BCOriginalSize;
    }

    public void JumpLanded()
    {
        m_BC.size = m_BCOriginalSize;
    }

    public void Crouch(bool isCrouching)
    {
        m_SRTransform.localScale = new Vector3(m_SRTransform.localScale.x, (isCrouching ? m_SRTransform.localScale.y / 2 : m_SRTransform.localScale.y * 2), m_SRTransform.localScale.z);
    }
}
