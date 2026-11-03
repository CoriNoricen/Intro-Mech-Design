using UnityEngine;
using UnityEngine.InputSystem;

public class AssessmentOneCharacterHandling : MonoBehaviour
{
    private CharacterMovement m_CharacterMovement;
    private PlayerControls m_ActionMap;
    
    private void Awake()
    {
        m_ActionMap = new PlayerControls();

        m_CharacterMovement = GetComponent<CharacterMovement>();
    }

    #region Bindings
    private void OnEnable()
    {
        m_ActionMap.Enable();

        m_ActionMap.Default.MoveHoriz.performed += Handle_MovePerformed;
        m_ActionMap.Default.MoveHoriz.canceled += Handle_MoveCancelled;

        m_ActionMap.Default.Jump.performed += Handle_JumpPerformed;
        m_ActionMap.Default.Jump.canceled += Handle_JumpCanceled;

        m_ActionMap.Default.Interact.performed += Handle_InteractPerformed;

        m_ActionMap.Default.Crouch.performed += Handle_CrouchPerformed;
        m_ActionMap.Default.Crouch.canceled += Handle_CrouchCanceled;

        m_ActionMap.Default.SprintHoriz.performed += Handle_SprintPerformed;
        m_ActionMap.Default.SprintHoriz.canceled += Handle_SprintCancelled;
    }

    private void OnDisable()
    {
        m_ActionMap.Disable();

        m_ActionMap.Default.MoveHoriz.performed -= Handle_MovePerformed;
        m_ActionMap.Default.MoveHoriz.canceled -= Handle_MoveCancelled;

        m_ActionMap.Default.Jump.performed -= Handle_JumpPerformed;
        m_ActionMap.Default.Jump.canceled -= Handle_JumpCanceled;

        m_ActionMap.Default.Interact.performed += Handle_InteractPerformed;

        m_ActionMap.Default.Crouch.performed -= Handle_CrouchPerformed;
        m_ActionMap.Default.Crouch.canceled -= Handle_CrouchCanceled;

        m_ActionMap.Default.SprintHoriz.performed -= Handle_SprintPerformed;
        m_ActionMap.Default.SprintHoriz.canceled -= Handle_SprintCancelled;
    }
    #endregion

    #region InputFunctions
    private void Handle_MovePerformed(InputAction.CallbackContext context)
    {
        m_CharacterMovement.SetMovement(context.ReadValue<float>());
    }
    private void Handle_MoveCancelled(InputAction.CallbackContext context)
    {
        m_CharacterMovement.SetMovement(0);
    }

    private void Handle_SprintPerformed(InputAction.CallbackContext context)
    {
        m_CharacterMovement.SetSprint(true);
    }
    private void Handle_SprintCancelled(InputAction.CallbackContext context)
    {
        m_CharacterMovement.SetSprint(false);
    }

    private void Handle_JumpPerformed(InputAction.CallbackContext context)
    {
        m_CharacterMovement.JumpPerformed();
    }
    private void Handle_JumpCanceled(InputAction.CallbackContext context)
    {
        m_CharacterMovement.JumpCanceled();
    }

    private void Handle_InteractPerformed(InputAction.CallbackContext context)
    {
        m_CharacterMovement.InteractPerformed();
    }

    private void Handle_CrouchPerformed(InputAction.CallbackContext context)
    {
        m_CharacterMovement.CrouchPerformed();
    }
    private void Handle_CrouchCanceled(InputAction.CallbackContext context)
    {
        m_CharacterMovement.CrouchCanceled();
    }
    #endregion
}
