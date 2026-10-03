using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterMovement : MonoBehaviour
{
	private Rigidbody2D m_RB;

	[SerializeField] private float m_MoveSpeed, m_JumpStrength;
	[SerializeField] private Transform m_RaycastPosition;
	[SerializeField] private LayerMask m_GroundLayer;
	private float m_InMove;
    private PlayerControls m_ActionMap;

    //----------------------------------------------------------------------------------------------------------
    //----------------------------------------------------------------------------------------------------------

    #region Grounded variables
    private bool _isGrounded;
    private bool m_IsGrounded
    {
        get => _isGrounded;
        set
        {
            switch (_isGrounded, value)
            {
                case (true, false):
                    //Leaving ground but not by jumping
                    if (m_RB.linearVelocityY > 0)
                        m_JumpState = PlayerJumpState.Rising;
                    else
                        m_JumpState = PlayerJumpState.Falling;
                    break;
                case (false, true):
                    //Landing on ground
                    m_JumpState = PlayerJumpState.Landed;
                    break;
            }
            //to keep track of previous state
            _isGrounded = value;
        }
    }
    #endregion

    #region Player Jump States
    private enum PlayerJumpState
    {
        Landed,
        Rising,
        Peak,
        Falling
    };
    private PlayerJumpState _jumpState;
    private PlayerJumpState m_JumpState
    {
        get => _jumpState;
        set
        {
            //ensures mass is set properly (clamp faaling speed)
            if (_jumpState == PlayerJumpState.Falling)
                m_RB.mass /= 5;

            _jumpState = value;
            switch (_jumpState)
            {
                case (PlayerJumpState.Landed):
                    //Player not jumping
                    JumpLanded();
                    break;
                case (PlayerJumpState.Rising):
                    //Player rising in jump
                    JumpRising();
                    break;
                case (PlayerJumpState.Peak):
                    //Player at peak of jump
                    JumpPeak();
                    break;
                case (PlayerJumpState.Falling):
                    //Player falling in jump
                    JumpFalling();
                    break;
            }
        }
    }
    #endregion

    //May be deleted as may be unnecessary
    #region Jump Buffering States
    private bool _jumpBuffered;
    private bool m_JumpBuffered
    {
        get => _jumpBuffered;
        set
        {
            switch (_jumpBuffered, value)
            {
                case (false, true):
                    //jumping while in the air
                    
                    break;
                case (true, false):
                    //jump no longer buffered

                    break;
            }
            //to keep track of previous state
            _jumpBuffered = value;
        }
    }
    #endregion

    //coyote time variables
    [SerializeField] private float m_CoyoteTimeThreshold = 0.4f;
    private float m_CoyoteTimeBeginning = 0.0f;

    //jump buffering variables
    [SerializeField] private float m_JumpBufferThreshold = 0.4f;
    private float m_JumpBufferBeginning = 0.0f;
    private float m_JumpBufferEnd = 0.0f;

    //anti-gravity apex and early fall variables
    private bool m_HasPeaked = false;
    private bool m_AtPeak = false;

    private void Awake()
    {
        m_ActionMap = new PlayerControls();

		m_RB = GetComponent<Rigidbody2D>();
    }

    #region Bindings
    private void OnEnable()
    {
        m_ActionMap.Enable();

        m_ActionMap.Default.MoveHoriz.performed += Handle_MovePerformed;
        m_ActionMap.Default.MoveHoriz.canceled += Handle_MoveCancelled;
        m_ActionMap.Default.Jump.performed += Handle_JumpPerformed;
        m_ActionMap.Default.Jump.canceled += Handle_JumpCanceled;
    }

    private void OnDisable()
    {
        m_ActionMap.Disable();

        m_ActionMap.Default.MoveHoriz.performed -= Handle_MovePerformed;
        m_ActionMap.Default.MoveHoriz.canceled -= Handle_MoveCancelled;
        m_ActionMap.Default.Jump.performed -= Handle_JumpPerformed;
    }
    #endregion

    #region InputFunctions

    private void Handle_MovePerformed(InputAction.CallbackContext context)
    {
        m_InMove = context.ReadValue<float>();
    }
    private void Handle_MoveCancelled(InputAction.CallbackContext context)
    {
        m_InMove = 0f;
    }

    private void Handle_JumpPerformed(InputAction.CallbackContext context)
    {
        //calculate if coyote jump should happen
        float coyoteTime = Time.time;
        float c = coyoteTime - m_CoyoteTimeBeginning;

        if (m_IsGrounded)
        {
            //chag=nge AddForce to setting Velocity?
            m_RB.AddForce(Vector2.up * m_JumpStrength * m_RB.mass, ForceMode2D.Impulse);
        }
        else if (c <= m_CoyoteTimeThreshold)
        {
            m_RB.AddForce(Vector2.up * m_JumpStrength * m_RB.mass, ForceMode2D.Impulse);
            m_JumpState = PlayerJumpState.Rising;
        }
        else
        {
            //jump buffering
            m_JumpBufferBeginning = Time.time;
        }
    }
    private void Handle_JumpCanceled(InputAction.CallbackContext context)
    {
        //calculate jump duration
        m_JumpBufferEnd = Time.time;

        //added to prevent slowed falling when spammed
        if (m_JumpState == PlayerJumpState.Rising && m_AtPeak == false)
        {
            m_AtPeak = true;
            m_JumpState = PlayerJumpState.Peak;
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
        while (m_JumpState == PlayerJumpState.Rising)
        {
            if (m_RB.linearVelocityY < 1.0f)
                m_JumpState = PlayerJumpState.Peak;
            yield return null;
        }
    }

    private void JumpPeak()
    {
        Debug.Log(m_JumpState);
        m_HasPeaked = true;
        m_RB.gravityScale *= 0.75f;

        StartCoroutine(StartFalling());
    }

    private IEnumerator StartFalling()
    {
        while (m_JumpState == PlayerJumpState.Peak)
        {
            if (m_RB.linearVelocityY < 0.0f) 
                m_JumpState = PlayerJumpState.Falling;
            yield return null;
        }
    }

    private void JumpFalling()
    {
        m_RB.mass *= 5;

        if (m_HasPeaked)
        {
            m_RB.gravityScale /= 0.75f;
            m_HasPeaked = false;
        }
        else
        {
            m_CoyoteTimeBeginning = Time.time;
        }
    }

    private void JumpLanded()
    {
        //allows for varying jump heights again
        m_AtPeak = false;

        //buffer jump check
        float bufferTime = Time.time;
        if (bufferTime - m_JumpBufferBeginning <= m_JumpBufferThreshold)
        {
            //buffer jump
            JumpBuffering();
        }
    }

    private void JumpBuffering()
    {
        //jump and start coroutine - may just make this function the coroutine unsure yet
    }
    #endregion

    private void FixedUpdate()
	{
		m_RB.linearVelocityX = m_MoveSpeed * m_InMove;

        m_IsGrounded = Physics2D.Raycast(m_RaycastPosition.position, Vector2.down, 0.1f, m_GroundLayer);
	}
}
