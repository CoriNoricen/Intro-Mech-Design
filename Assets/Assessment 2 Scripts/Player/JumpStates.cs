using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class JumpStates : CharacterInit
{
    private Rigidbody2D m_RB;
    private MovementMech m_MovementMech;
    private ColliderMech m_ColliderMech;

    //for raycasting
    private Transform m_RaycastPosition;
    public LayerMask m_GroundLayer;

    //killable coroutine variables
    private Coroutine m_CMove;
    private bool m_IsJumpActive;

    [SerializeField] private float m_StartPeakGrav = 1.0f;
    [SerializeField] private float m_FallDist = 10.75f;

    private float PlayerHardFallDist = 0;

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
                    if (m_RB.linearVelocityY > 0.1f)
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
        m_ColliderMech = GetComponentInChildren<ColliderMech>();

        m_RaycastPosition = GameObject.FindGameObjectWithTag("GroundController").GetComponent<Transform>();

        if (!m_IsJumpActive)
        {
            m_IsJumpActive = true;
            m_CMove = StartCoroutine(C_JumpUpdate());
        }
    }

    #region Jump Functions
    private void JumpRising()
    {
        m_PlayerJuiceController.ApplyJuice(PlayerJuiceController.PlayerStates.Jumping);

        m_MovementMech.JumpRising();
        m_ColliderMech.JumpRising();

        StartCoroutine(StartPeak());

        //kill coroutine
        m_IsJumpActive = false;
    }

    private IEnumerator C_JumpUpdate()
    {
        while (m_IsJumpActive)
        {
            yield return new WaitForFixedUpdate();
            m_IsGrounded = Physics2D.OverlapBox(m_RaycastPosition.position, new Vector2(0.85f, 0.25f), 0f, m_GroundLayer);
        }
    }

    private IEnumerator StartPeak()
    {
        while (m_JumpState == PlayerJumpState.Rising)
        {
            if (m_RB.linearVelocityY < m_StartPeakGrav)
                m_JumpState = PlayerJumpState.Peak;
            yield return null;
        }
    }

    private void JumpPeak()
    {
        m_PlayerJuiceController.ApplyJuice(PlayerJuiceController.PlayerStates.JumpingToFalling);

        m_MovementMech.JumpPeak();
        m_ColliderMech.JumpPeak();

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
        m_PlayerJuiceController.ApplyJuice(PlayerJuiceController.PlayerStates.Falling);

        m_MovementMech.JumpFalling();
        m_ColliderMech.JumpFalling();

        //restart ground coroutine
        if (!m_IsJumpActive)
        {
            m_IsJumpActive = true;
            m_CMove = StartCoroutine(C_JumpUpdate());
        }
        else
        {
            StopCoroutine(m_CMove);
            m_CMove = StartCoroutine(C_JumpUpdate());
        }

        //start falling tracker here
        PlayerHardFallDist = gameObject.transform.position.y;
    }

    private void JumpLanded()
    {
        if (!m_IsJumpActive)
        {
            m_IsJumpActive = true;
            m_CMove = StartCoroutine(C_JumpUpdate());
        }

        m_MovementMech.JumpLanded();
        m_ColliderMech.JumpLanded();

        m_PlayerJuiceController.ApplyDefaultJuice(PlayerJuiceController.PlayerStates.Falling);
        //checks whether to play hard fall
        if (PlayerHardFallDist - gameObject.transform.position.y >= m_FallDist)
            m_PlayerJuiceController.ApplyJuice(PlayerJuiceController.PlayerStates.Landing);

    }
    #endregion
}
