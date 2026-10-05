using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterMovement : MonoBehaviour
{
    private JumpStates m_JS;
    private MovementMech m_MM;

	private Rigidbody2D m_RB;

	[SerializeField] private float m_MoveSpeed, m_JumpStrength;
	[SerializeField] private Transform m_RaycastPosition;
	[SerializeField] private LayerMask m_GroundLayer;
	private float m_InMove;

    private void Awake()
    {
        m_JS = GetComponent<JumpStates>();
        m_MM = GetComponent<MovementMech>();

        m_RB = GetComponent<Rigidbody2D>();
    }

    #region InputFunctions

    private void JumpPerformed()
    {
        //calculate if coyote jump should happen
        float coyoteTime = Time.time;
        float c = coyoteTime - m_MM.m_CoyoteTimeBeginning;

        if (m_JS.m_IsGrounded)
        {
            //chag=nge AddForce to setting Velocity?
            m_RB.AddForce(Vector2.up * m_JumpStrength * m_RB.mass, ForceMode2D.Impulse);
        }
        else if (c <= m_MM.m_CoyoteTimeThreshold)
        {
            m_RB.AddForce(Vector2.up * m_JumpStrength * m_RB.mass, ForceMode2D.Impulse);
            m_JS.m_JumpState = JumpStates.PlayerJumpState.Rising;
        }
        else
        {
            //jump buffering
            m_MM.m_JumpBufferBeginning = Time.time;
        }
    }
    private void JumpCanceled()
    {
        //calculate jump duration
        m_MM.m_JumpBufferEnd = Time.time;

        //added to prevent slowed falling when spammed
        if (m_JS.m_JumpState == JumpStates.PlayerJumpState.Rising && m_MM.m_AtPeak == false)
        {
            m_MM.m_AtPeak = true;
            m_JS.m_JumpState = JumpStates.PlayerJumpState.Peak;
            m_RB.linearVelocityY /= 2;
        }
    }
    #endregion

    #region Jump Functions
    private void JumpRising()
    {
        StartCoroutine(StartPeak());
    }

    private IEnumerator StartPeak()
    {
        while (m_JS.m_JumpState == JumpStates.PlayerJumpState.Rising)
        {
            if (m_RB.linearVelocityY < 1.0f)
                m_JS.m_JumpState = JumpStates.PlayerJumpState.Peak;
            yield return null;
        }
    }

    private void JumpPeak()
    {
        m_MM.m_HasPeaked = true;
        m_RB.gravityScale *= 0.75f;

        StartCoroutine(StartFalling());
    }

    private IEnumerator StartFalling()
    {
        while (m_JS.m_JumpState == JumpStates.PlayerJumpState.Peak)
        {
            if (m_RB.linearVelocityY < 0.0f)
                m_JS.m_JumpState = JumpStates.PlayerJumpState.Falling;
            yield return null;
        }
    }

    private void JumpFalling()
    {
        m_RB.mass *= 5;

        if (m_MM.m_HasPeaked)
        {
            m_RB.gravityScale /= 0.75f;
            m_MM.m_HasPeaked = false;
        }
        else
        {
            m_MM.m_CoyoteTimeBeginning = Time.time;
        }
    }

    private void JumpLanded()
    {
        //allows for varying jump heights again
        m_MM.m_AtPeak = false;

        //buffer jump check
        float bufferTime = Time.time;
        //if (bufferTime - m_MM.m_JumpBufferBeginning <= m_JumpBufferThreshold)
        //{
        //    //buffer jump
        //    JumpBuffering();
        //}
    }
    #endregion

    private void FixedUpdate()
	{
		m_RB.linearVelocityX = m_MoveSpeed * m_InMove;

        m_JS.m_IsGrounded = Physics2D.Raycast(m_RaycastPosition.position, Vector2.down, 0.1f, m_GroundLayer);
	}
}
