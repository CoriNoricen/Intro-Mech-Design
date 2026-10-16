using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterMovement : MonoBehaviour
{
    private JumpStates m_JS;
    private MovementMech m_MovementMech;

	private Rigidbody2D m_RB;
    //physics materials
    [SerializeField] private PhysicsMaterial2D[] m_PhysicsMaterial;

    //killable coroutine variables
    private Coroutine m_CMove;
    private bool m_IsMoveActive;

    //movement variables
	[SerializeField] private float m_MoveSpeed, m_JumpStrength;
	private float m_InMove;

    //variable jump height
    private float m_MoveJumpModifier = 1.0f;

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
        {
            m_MoveJumpModifier = 1.0f;
            m_IsMoveActive = false;

            m_RB.sharedMaterial = m_PhysicsMaterial[1];
        }
        else
        {
            if (m_IsMoveActive) { return; }

            m_MoveJumpModifier = 1.2f;
            m_IsMoveActive = true;

            m_RB.sharedMaterial = m_PhysicsMaterial[0];

            m_CMove = StartCoroutine(C_MoveUpdate());
        }
    }

    private IEnumerator C_MoveUpdate()
    {
        while (m_IsMoveActive)
        {
            yield return new WaitForFixedUpdate();
            m_RB.AddForceX(m_MoveSpeed * m_InMove * m_MovementMech.m_SpeedApexModifier);

            if (Mathf.Abs(m_RB.linearVelocityX) >= m_MoveSpeed)
            {
                m_RB.linearVelocityX = m_RB.linearVelocityX > 0 ? m_MoveSpeed : -m_MoveSpeed;
            }


        }
    }

    /// <summary>
    /// For when jump is performed. Divider is used for jump buffering
    /// </summary>
    /// <param name="divider"></param>
    public void JumpPerformed(int divider = 1)
    {
        if (m_JS.m_JumpState == JumpStates.PlayerJumpState.Landed)
        {
            m_RB.linearVelocityY = Vector2.up.y * m_JumpStrength * m_MoveJumpModifier / divider;
        }
        else if (m_MovementMech.IsInCoyoteTime())
        {
            m_RB.linearVelocityY = Vector2.up.y * m_JumpStrength * m_MoveJumpModifier;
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
        //set jump buffer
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
