using System.Collections;
using System.Linq;
using UnityEngine;

public class ColliderMech : MonoBehaviour
{
    private BoxCollider2D m_BC;
    //private BoxCollider2D m_BCTrigger;
    private JumpStates m_JS;

    private Vector2 m_BCOriginalSize;
    private Vector2 m_BCReducedSize;

    private void Awake()
    {
        m_BC = gameObject.transform.root.GetComponentsInChildren<BoxCollider2D>().ToArray()[1];
        //m_BCTrigger = GetComponent<BoxCollider2D>();

        m_JS = gameObject.transform.root.GetComponent<JumpStates>();
    }

    private void Start()
    {
        m_BCOriginalSize = m_BC.size;
        m_BCReducedSize = new Vector2(m_BC.size.x * 0.3f, m_BC.size.y);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        StartCoroutine(Wait());
    }

    private IEnumerator Wait()
    {
        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();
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
