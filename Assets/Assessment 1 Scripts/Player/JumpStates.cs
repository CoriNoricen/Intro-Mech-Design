using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class JumpStates : MonoBehaviour
{
    private Rigidbody2D m_RB;
    private MovementMech m_MovementMech;

    //for raycasting
    [SerializeField] private Transform m_RaycastPosition;
    [SerializeField] private LayerMask m_GroundLayer;

    //killable coroutine variables
    private Coroutine m_CMove;
    private bool m_IsJumpActive;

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
    public enum PlayerJumpState
    {
        Landed,
        Rising,
        Peak,
        Falling
    };
    private PlayerJumpState _jumpState;
    public PlayerJumpState m_JumpState
    {
        get => _jumpState;
        set
        {
            //ensures mass is set properly (clamp falling speed)
            //if (_jumpState == PlayerJumpState.Falling)
            //    m_RB.mass /= 5;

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

    private void Awake()
    {
        m_RB = GetComponent<Rigidbody2D>();
        m_MovementMech = GetComponent<MovementMech>();

        if (!m_IsJumpActive)
        {
            m_IsJumpActive = true;
            m_CMove = StartCoroutine(C_JumpUpdate());
        }
    }

    #region Jump Functions
    private void JumpRising()
    {
        m_MovementMech.JumpRising();
        StartCoroutine(StartPeak());

        //kill coroutine
        m_IsJumpActive = false;
    }

    private IEnumerator C_JumpUpdate()
    {
        Debug.Log(1);
        while (m_IsJumpActive)
        {
            yield return new WaitForFixedUpdate();
            m_IsGrounded = Physics2D.Raycast(m_RaycastPosition.position, Vector2.down, 0.1f, m_GroundLayer);
        }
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
        m_MovementMech.JumpPeak();

        StartCoroutine(StartFalling());
    }

    private IEnumerator StartFalling()
    {
        while (m_JumpState == JumpStates.PlayerJumpState.Peak)
        {
            if (m_RB.linearVelocityY < 0.0f)
                m_JumpState = JumpStates.PlayerJumpState.Falling;
            yield return null;
        }
    }

    private void JumpFalling()
    {
        //restart ground coroutine
        if (!m_IsJumpActive)
        {
            m_IsJumpActive = true;
            m_CMove = StartCoroutine(C_JumpUpdate());
        }

        m_MovementMech.JumpFalling();
    }

    private void JumpLanded()
    {
        m_MovementMech.JumpLanded();
    }
    #endregion

    //May be deleted as may be unnecessary
    #region Jump Buffering States
    private bool _jumpBuffered;
    public bool m_JumpBuffered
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
}
