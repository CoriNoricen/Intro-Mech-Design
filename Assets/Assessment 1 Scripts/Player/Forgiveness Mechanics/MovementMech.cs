using Unity.VisualScripting;
using UnityEngine;

public class MovementMech : MonoBehaviour
{
    #region variables
    private CharacterMovement m_CM;
    private Rigidbody2D m_RB;

    //Anti-gravity and Early fall Variables
    private bool m_HasPeaked = false;
    public bool m_AtPeak = false;

    [Header("Coyote Time Variables")]
    [SerializeField] private float m_CoyoteTimeThreshold = 0.4f;
    private float m_CoyoteTimeBeginning = 0.0f;

    [Header("Jump Buffering Variables")]
    [SerializeField] private float m_JumpBufferThreshold = 0.2f;
    private float m_JumpBufferBeginning = -4.0f;
    private bool m_JumpBufferEnded = false;

    //STILL NEED TO CLAMP THE SPEED
    [Header("Clamp Falling Speed Variables")]
    [SerializeField] private float m_GravityIncrease = 2;
    private float m_GravityScale;

    public float m_SpeedApexModifier = 2;

    #endregion

    //-------------------------------------------------------------------------

    private void Awake()
    {
        m_CM = GetComponent<CharacterMovement>();
        
        m_RB = GetComponent<Rigidbody2D>();

        m_GravityScale = m_RB.gravityScale;
    }

    public bool IsInCoyoteTime()
    {
        //calculate if coyote jump should happen
        float coyoteTime = Time.time;
        coyoteTime -= m_CoyoteTimeBeginning;

        return coyoteTime - m_CoyoteTimeThreshold <= 0.0f;
    }

    public void SetJumpBufferTimes(int bufferNum = 0)
    {
        switch (bufferNum)
        {
            case 0:
                m_JumpBufferBeginning = Time.time;
                break;
            case 1:
                m_JumpBufferEnded = true;
                break;
        }
    }

    #region Jump States
    public void JumpRising()
    {
        //reset Clamp Falling Speed
        if (m_RB.gravityScale > 1)
            m_RB.gravityScale = m_GravityScale;

        //Speed Apex
        m_SpeedApexModifier *= 3;
    }

    public void JumpPeak()
    {
        m_HasPeaked = true;
        m_RB.gravityScale *= 0.75f;
    }

    public void JumpFalling()
    {
        //reset jump buffer
        m_JumpBufferEnded = false;

        //for coyote time and anti-gravity apex
        if (m_HasPeaked)
        {
            m_RB.gravityScale /= 0.75f;
        }
        else
        {
            Debug.Log($"called {Time.time}");
            m_CoyoteTimeBeginning = Time.time;
        }

        //for Clamp Falling Speed
        m_RB.gravityScale *= m_GravityIncrease;
    }

    public void JumpLanded()
    {
        //allows for varying jump heights again
        m_AtPeak = false;
        m_HasPeaked = false;

        //Speed Apex Reset
        if (m_SpeedApexModifier > 2)
            m_SpeedApexModifier /= 3;

        //buffer jump check
        float bufferTime = Time.time;
        if (bufferTime - m_JumpBufferBeginning <= m_JumpBufferThreshold)
        {
            if (m_JumpBufferEnded)
                //buffer jump with no height
                m_CM.JumpPerformed(2);
            else
                //buffer jump
                m_CM.JumpPerformed();
        }

        //reset jump buffer
        m_JumpBufferEnded = false;

        //reset Clamp Falling Speed
        if (m_RB.gravityScale > 1)
            m_RB.gravityScale = m_GravityScale;
    }
    #endregion
}
