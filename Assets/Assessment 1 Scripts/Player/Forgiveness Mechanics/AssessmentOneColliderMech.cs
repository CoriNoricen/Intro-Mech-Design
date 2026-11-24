using System.Collections;
using System.Linq;
using UnityEngine;

public class AssessmentOneColliderMech : MonoBehaviour
{
    private Rigidbody2D m_RB;
    private BoxCollider2D m_BC;
    private JumpStates m_JS;
    private CharacterMovement m_CM;
    private Transform m_SRTransform;

    [SerializeField] private float m_SizeReduction = 0.6f;
    [SerializeField] private float m_WaitTime = 3;
    [SerializeField] private float m_VelocityChanger = 1;

    private Vector2 m_BCOriginalSize;
    private Vector2 m_BCReducedSizeHoriz, m_BCReducedSizeVert, m_BCReducedSize;

    private Coroutine C_FindHorizVert = null;
    private bool m_IsSearching = false;

    private void Awake()
    {
        m_RB = gameObject.transform.root.GetComponent<Rigidbody2D>();
        m_BC = gameObject.transform.root.GetComponentsInChildren<BoxCollider2D>().ToArray()[1];
        m_JS = gameObject.transform.root.GetComponent<JumpStates>();
        m_CM = gameObject.transform.root.GetComponent<CharacterMovement>();
        m_SRTransform = GetComponentInChildren<SpriteRenderer>().gameObject.transform;
    }

    private void Start()
    {
        //calclate reduced sizes
        m_BCOriginalSize = m_BC.size;
        m_BCReducedSizeHoriz = new Vector2(m_BC.size.x, m_BC.size.y * m_SizeReduction);
        m_BCReducedSizeVert = new Vector2(m_BC.size.x * m_SizeReduction, m_BC.size.y);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        StartCoroutine(Wait());
    }

    private IEnumerator Wait()
    {
        //waits before setting back to original collider
        for (int i = 0; i < m_WaitTime; i++)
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
        m_IsSearching = true;
        C_FindHorizVert = StartCoroutine(FindHorizVert());
    }

    public void JumpPeak()
    {
        m_IsSearching = false;
    }

    public void JumpFalling()
    {

    }

    public void JumpLanded()
    {

    }

    public void Crouch(bool isCrouching)
    {
        //needs fixing before properly implemented
        m_BC.size = new Vector2(m_BC.size.x, (isCrouching ? m_BC.size.y / 2 : m_BC.size.y * 2));
        m_BC.transform.localPosition = new Vector2(m_BC.transform.localPosition.x, (isCrouching ? -0.5f : 0));
    }

    private IEnumerator FindHorizVert()
    {
        while (m_IsSearching)
        {
            yield return new WaitForFixedUpdate();
            if (m_CM.IsMoving())
            {
                m_BCReducedSize = m_BCReducedSizeHoriz;
            }
            else
            {
                m_BCReducedSize = m_BCReducedSizeVert;
            }

            m_BC.size = m_BCReducedSize;
        }

        m_BC.size = m_BCOriginalSize;
    }
}
