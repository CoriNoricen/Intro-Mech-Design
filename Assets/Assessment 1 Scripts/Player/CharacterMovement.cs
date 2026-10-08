using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterMovement : MonoBehaviour
{
    private JumpStates m_JS;
    private MovementMech m_MovementMech;

	private Rigidbody2D m_RB;

    //killable coroutine variables
    private Coroutine m_CMove;
    private bool m_IsMoveActive;

	[SerializeField] private float m_MoveSpeed, m_JumpStrength;
	private float m_InMove;

    private void Awake()
    {
        m_JS = GetComponent<JumpStates>();
        m_MovementMech = GetComponent<MovementMech>();

        m_RB = GetComponent<Rigidbody2D>();
    }

    #region InputFunctions
    public void SetMovement(float direction)
    {
        m_InMove = direction;

        if (m_InMove == 0)
            m_IsMoveActive = false;
        else
        {
            if (m_IsMoveActive) { return; }

            m_IsMoveActive = true;
            m_CMove = StartCoroutine(C_MoveUpdate());
        }
    }

    private IEnumerator C_MoveUpdate()
    {
        while (m_IsMoveActive)
        {
            yield return new WaitForFixedUpdate();
            m_RB.linearVelocityX = m_MoveSpeed * m_InMove;
        }
    }

    public void JumpPerformed()
    {
        if (m_JS.m_JumpState == JumpStates.PlayerJumpState.Landed)
        {
            //change AddForce to setting Velocity?
            m_RB.AddForce(Vector2.up * m_JumpStrength * m_RB.mass, ForceMode2D.Impulse);
        }
        else if (m_MovementMech.IsInCoyoteTime())
        {
            m_RB.AddForce(Vector2.up * m_JumpStrength * m_RB.mass, ForceMode2D.Impulse);
            m_JS.m_JumpState = JumpStates.PlayerJumpState.Rising;
        }
        else
        {
            //jump buffering
            m_MovementMech.SetJumpBufferTimes(0);
        }
    }
    public void JumpCanceled()
    {
        //calculate jump duration
        m_MovementMech.SetJumpBufferTimes(1);

        //added to prevent slowed falling when spammed
        if (m_JS.m_JumpState == JumpStates.PlayerJumpState.Rising && m_MovementMech.m_AtPeak == false)
        {
            m_MovementMech.m_AtPeak = true;
            m_JS.m_JumpState = JumpStates.PlayerJumpState.Peak;
            m_RB.linearVelocityY /= 2;
        }
    }
    #endregion
}
