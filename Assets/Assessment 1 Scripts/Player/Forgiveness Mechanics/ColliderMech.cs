using System.Collections;
using System.Linq;
using UnityEngine;

public class ColliderMech : MonoBehaviour
{
    private BoxCollider2D m_BC;
    private JumpStates m_JS;
    private Transform m_SRTransform;


    private Vector2 m_BCOriginalSize;
    private Vector2 m_BCReducedSize;

    private void Awake()
    {
        m_BC = gameObject.transform.root.GetComponentsInChildren<BoxCollider2D>().ToArray()[1];
        m_SRTransform = GetComponentInChildren<SpriteRenderer>().gameObject.transform;

        m_JS = gameObject.transform.root.GetComponent<JumpStates>();
    }

    private void Start()
    {
        m_BCOriginalSize = m_BC.size;
        m_BCReducedSize = new Vector2(m_BC.size.x, m_BC.size.y * 0.6f);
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
}
