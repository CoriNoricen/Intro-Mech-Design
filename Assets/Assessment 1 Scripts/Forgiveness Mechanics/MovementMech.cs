using UnityEngine;

public class MovementMech : MonoBehaviour
{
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

    //coyote time variables
    [SerializeField] public float m_CoyoteTimeThreshold = 0.4f;
    public float m_CoyoteTimeBeginning = 0.0f;

    //jump buffering variables
    [SerializeField] private float m_JumpBufferThreshold = 0.4f;
    public float m_JumpBufferBeginning = 0.0f;
    public float m_JumpBufferEnd = 0.0f;

    //anti-gravity apex and early fall variables
    public bool m_HasPeaked = false;
    public bool m_AtPeak = false;
}
