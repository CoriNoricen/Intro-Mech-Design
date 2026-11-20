using System.Collections;
using System.Runtime.InteropServices.WindowsRuntime;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterMovement : CharacterInit
{
    #region variables
    private JumpStates m_JS;
    private MovementMech m_MovementMech;
    private ColliderMech m_ColliderMech;

	private Rigidbody2D m_RB;

    [Header("Physics Materials and Layers")]
    [SerializeField] private PhysicsMaterial2D[] m_PhysicsMaterial = { null, null };
    //ground layers
    [SerializeField] private LayerMask m_InteractLayer, m_PhaseableLayer;

    //killable coroutine variables
    private Coroutine m_CMove, m_CCrouch;
    public static bool m_IsMoveActive;
    private bool m_IsCrouchActive;
    private bool m_FrictionMaterial = false;

    [Header("Movement Variables")]
	[SerializeField] private float m_MoveSpeed = 5, m_SprintMod = 1.5f, m_CrouchMod = 0.75f, m_JumpStrength = 10;
	private float m_InMove, m_Direction = 1, m_SprintSpeed = 1;
    private Transform m_CrouchRaycastPosition;
    public static bool m_IsCrouched = false;
    private bool m_AtEdge = false;

    //variable jump height
    private float m_MoveJumpModifier = 1.0f;

    //look down
    private CameraTracker m_Camera;
    private bool m_LookingDown = false;
    [SerializeField] private float m_LookDownLength;
    #endregion

    private void Awake()
    {
        m_JS = GetComponent<JumpStates>();
        m_MovementMech = GetComponent<MovementMech>();
        m_ColliderMech = GetComponentInChildren<ColliderMech>();

        m_RB = GetComponent<Rigidbody2D>();

        m_CrouchRaycastPosition = GameObject.FindGameObjectWithTag("GroundController").GetComponent<Transform>();
    }

    public bool IsMoving() { return !(m_InMove == 0); }

    #region InputFunctions
    public void SetMovement(float direction)
    {
        m_InMove = direction;

        if (m_InMove == 0)
        {
            m_IsMoveActive = false;

            if (!m_FrictionMaterial)
            {
                m_RB.sharedMaterial = m_PhysicsMaterial[1];
                m_FrictionMaterial = true;
            }

            //applies juice
            m_PlayerJuiceController.ApplyJuice(PlayerJuiceController.PlayerStates.Idle);

        }
        else
        {
            m_Direction = m_InMove;

            if (m_IsMoveActive) { return; }
            m_IsMoveActive = true;

            if (m_FrictionMaterial)
            {
                m_RB.sharedMaterial = m_PhysicsMaterial[0];
                m_FrictionMaterial = false;
            }

            m_CMove = StartCoroutine(C_MoveUpdate());

            //applies juice
            m_PlayerJuiceController.FlipSprite((int)direction);
            m_PlayerJuiceController.ApplyJuice(PlayerJuiceController.PlayerStates.Walking);
        }
    }

    public void SetSprint(bool isSprinting)
    {
        if (m_IsCrouched) { return; }

        m_SprintSpeed = isSprinting ? m_SprintMod : 1;
        m_MoveJumpModifier = isSprinting ? 1.2f : 1.0f;
    }

    private IEnumerator C_MoveUpdate()
    {
        if (!m_FrictionMaterial && ((m_InMove > 0 && m_RB.linearVelocityX < 0) || (m_InMove < 0 && m_RB.linearVelocityX > 0)))
        {
            m_RB.sharedMaterial = m_PhysicsMaterial[1];
            m_FrictionMaterial = true;
        }

        while (m_IsMoveActive)
        {
            yield return new WaitForFixedUpdate();
            if (!m_AtEdge)
                m_RB.AddForceX(m_MoveSpeed * m_SprintSpeed * m_InMove * m_MovementMech.m_SpeedApexModifier);
            else
                m_RB.linearVelocityX = 0;

            if (Mathf.Abs(m_RB.linearVelocityX) >= m_MoveSpeed * m_SprintSpeed)
            {
                m_RB.linearVelocityX = m_RB.linearVelocityX > 0 ? m_MoveSpeed * m_SprintSpeed : -m_MoveSpeed * m_SprintSpeed;
            }

            if (m_FrictionMaterial && ((m_InMove > 0 && m_RB.linearVelocityX >= 0) || (m_InMove < 0 && m_RB.linearVelocityX <= 0)))
            {
                m_RB.sharedMaterial = m_PhysicsMaterial[0];
                m_FrictionMaterial = false;
            }
        }
    }

    public void StickyFeetOnLand(float mod)
    { 
        if ((m_InMove > 0 && m_RB.linearVelocityX < 0) || (m_InMove < 0 && m_RB.linearVelocityX > 0))
        {
            m_RB.linearVelocityX *= -mod;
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
            //m_JS.m_JumpState = JumpStates.PlayerJumpState.Peak;
            m_RB.linearVelocityY /= 2;
        }
    }

    public void InteractPerformed()
    {
        Collider2D col = Physics2D.OverlapBox(new Vector2(transform.position.x + m_Direction, transform.position.y), new Vector2(1.1f, 1), 0, m_InteractLayer);

        if (col != null && col.transform.root.TryGetComponent<IInteractable>(out var interactable))
        {
            m_PlayerJuiceController.IsInteracting();
            //add ladder check here
            StartCoroutine(AttackInteraction(interactable));
        }

        if (col != null && col.gameObject.tag == "Ending")
            m_PlayerJuiceController.ApplyJuice(PlayerJuiceController.PlayerStates.Ending);
        else
            m_PlayerJuiceController.ApplyJuice(PlayerJuiceController.PlayerStates.Attacking);      
    }

    private IEnumerator AttackInteraction(IInteractable interactable)
    {
        yield return new WaitForSeconds(0.5f);
        interactable.Interact(gameObject);
    }

    public void LookDownPerformed()
    {
        if (m_LookingDown)
            return;

        if (m_Camera == null)
            m_Camera = Camera.main.GetComponent<CameraTracker>();

        m_LookingDown = true;
        m_Camera.m_PlayerHeight += m_LookDownLength;
    }
    public void LookDownCanceled()
    {
        if (!m_LookingDown)
            return;

        if (m_Camera == null)
            m_Camera = Camera.main.GetComponent<CameraTracker>();

        m_LookingDown = false;
        m_Camera.m_PlayerHeight -= m_LookDownLength;
    }

    public void CrouchPerformed()
    {
        m_ColliderMech.Crouch(true);

        m_IsCrouched = true;
        m_SprintSpeed = 0.8f;
        m_MoveJumpModifier = m_CrouchMod;

        StartCoroutine(C_CrouchUpdate());

        Collider2D col = Physics2D.OverlapBox(m_CrouchRaycastPosition.transform.position, new Vector2(1, 0.25f), 0, m_PhaseableLayer);

        if (m_JS.m_JumpState == JumpStates.PlayerJumpState.Landed && 
            col != null && col.gameObject.TryGetComponent<IPhaseable>(out var phaseable))
        {
            phaseable.RemoveCollision(gameObject);
        }

        m_PlayerJuiceController.ApplyJuice(PlayerJuiceController.PlayerStates.StartCrouching);
    }
    public void CrouchCanceled()
    {
        m_ColliderMech.Crouch(false);

        m_IsCrouched = false;
        m_AtEdge = false;

        m_SprintSpeed = 1;
        m_MoveJumpModifier = 1.0f;

        m_PlayerJuiceController.ApplyJuice(PlayerJuiceController.PlayerStates.EndCrouching);
    }

    private IEnumerator C_CrouchUpdate()
    {
        while (m_IsCrouched)
        {
            yield return new WaitForFixedUpdate();

            //check for overlap
            if (m_JS.m_JumpState == JumpStates.PlayerJumpState.Landed)
                m_AtEdge = !Physics2D.OverlapBox(
                    new Vector2(m_CrouchRaycastPosition.position.x + (m_InMove * 0.8f), m_CrouchRaycastPosition.position.y), new Vector2(0.91f, 0.1f), 0f, m_JS.m_GroundLayer);
            else
                m_AtEdge = false;
        }

        m_AtEdge = false;
    }

    public void SuicideStarted()
    {
        m_PlayerJuiceController.Suicide(0);
    }
    public void SuicidePerformed()
    {
        m_PlayerJuiceController.Suicide(2);
    }
    public void SuicideCanceled()
    {
        m_PlayerJuiceController.Suicide(1);
    }
    #endregion
}
