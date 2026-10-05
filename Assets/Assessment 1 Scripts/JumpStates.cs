using UnityEngine;
using UnityEngine.InputSystem;

public class JumpStates : MonoBehaviour
{
    #region Grounded variables
    private bool _isGrounded;
    public bool m_IsGrounded
    {
        get => _isGrounded;
        set
        {
            switch (_isGrounded, value)
            {
                case (true, false):
                    //Leaving ground but not by jumping
                    //if (m_RB.linearVelocityY > 0)
                    //    m_JumpState = PlayerJumpState.Rising;
                    //else
                    //    m_JumpState = PlayerJumpState.Falling;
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
            //ensures mass is set properly (clamp faaling speed)
            //if (_jumpState == PlayerJumpState.Falling)
            //    m_RB.mass /= 5;

            _jumpState = value;
            switch (_jumpState)
            {
                case (PlayerJumpState.Landed):
                    //Player not jumping
                    //JumpLanded();
                    break;
                case (PlayerJumpState.Rising):
                    //Player rising in jump
                    //JumpRising();
                    break;
                case (PlayerJumpState.Peak):
                    //Player at peak of jump
                    //JumpPeak();
                    break;
                case (PlayerJumpState.Falling):
                    //Player falling in jump
                    //JumpFalling();
                    break;
            }
        }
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
