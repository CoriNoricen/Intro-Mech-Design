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
    private bool m_IsGrounded;
    [SerializeField] private float m_coyoteTimeThreshold = 0.4f;
    private float m_coyoteTimeCounter;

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
        if ((m_IsGrounded || m_coyoteTimeCounter > 0) && m_RB.linearVelocityY <= 0)
        {
            m_RB.AddForce(Vector2.up * m_JumpStrength, ForceMode2D.Impulse);

            m_coyoteTimeCounter = 0;
        }
        else
        {
            StopAllCoroutines();
            StartCoroutine(JumpBuffer());
        }
    }
    private void Handle_JumpCanceled(InputAction.CallbackContext context)
    {
        if (m_RB.linearVelocityY > 0)
            m_RB.linearVelocityY /= 2;
    }
    #endregion

    //too quick (jumping too high) - Could be because adding force twice?
    private IEnumerator JumpBuffer()
    {
        float t = 0;
        while (t < 0.25)
        {
            if (m_IsGrounded)
            {
                m_RB.AddForce(Vector2.up * m_JumpStrength, ForceMode2D.Impulse);
                break;
            }
            t += Time.deltaTime;
            yield return null;
        }
    }

    private void Update()
    {
        if (m_IsGrounded)
        {
            m_coyoteTimeCounter = m_coyoteTimeThreshold;
        }
        else
        {
            m_coyoteTimeCounter -= Time.deltaTime;
        }
    }

    private void FixedUpdate()
	{
		m_RB.linearVelocityX = m_MoveSpeed * m_InMove;

        m_IsGrounded = Physics2D.Raycast(m_RaycastPosition.position, Vector2.down, 0.1f, m_GroundLayer);
	}
}
