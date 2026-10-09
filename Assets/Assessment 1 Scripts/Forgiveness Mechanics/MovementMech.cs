using UnityEngine;

public class MovementMech : MonoBehaviour
{
    #region variables
    private Rigidbody2D m_RB;

    //Anti-gravity and Early fall Variables
    private bool m_HasPeaked = false;
    public bool m_AtPeak = false;

    [Header("Coyote Time Variables")]
    [SerializeField] private float m_CoyoteTimeThreshold = 0.4f;
    private float m_CoyoteTimeBeginning = 0.0f;

    [Header("Jump Buffering Variables")]
    [SerializeField] private float m_JumpBufferThreshold = 0.4f;
    private float m_JumpBufferBeginning = 0.0f;
    private float m_JumpBufferEnd = 0.0f;


    #endregion

    //-------------------------------------------------------------------------

    private void Awake()
    {
        m_RB = GetComponent<Rigidbody2D>();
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
                m_JumpBufferEnd = Time.time;
                break;
        }
    }

    #region Jump States
    public void JumpRising()
    {
        
    }

    public void JumpPeak()
    {
        m_HasPeaked = true;
        m_RB.gravityScale *= 0.75f;
    }

    public void JumpFalling()
    {
        Debug.Log(0);
        //m_RB.mass *= 5;

        if (m_HasPeaked)
        {
            m_RB.gravityScale /= 0.75f;
        }
        else
        {
            m_CoyoteTimeBeginning = Time.time;
        }
    }

    public void JumpLanded()
    {
        //allows for varying jump heights again
        m_AtPeak = false;
        m_HasPeaked = false;

        //buffer jump check
        float bufferTime = Time.time;
        if (bufferTime - m_JumpBufferBeginning <= m_JumpBufferThreshold)
        {
            //buffer jump
            //JumpBuffering();
        }
    }
    #endregion
}
