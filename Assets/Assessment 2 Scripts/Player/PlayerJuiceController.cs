using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerJuiceController : MonoBehaviour
{
    private static Player m_PlayerSO;
    [SerializeField] private Animator m_Animator;
    [SerializeField] private AudioSource m_AudioSource;

    private SpriteRenderer m_SR;
    private BoxCollider2D m_BC;
    private Rigidbody2D m_RB;
    [SerializeField] private ParticleSystem m_RunningParticleSystem, m_LandingParticleSystem, m_JumpingParticleSystem;
    private ParticleSystem.MainModule m_RunningMain, m_LandingMain, m_JumpingMain;
    private HealthComponent m_HealthComponent;
    private CharacterHandling m_CharacterHandling;

    #region playerState enum
    public enum PlayerStates
    { 
        Idle,
        Walking, 
        StartCrouching,
        Crouching,
        EndCrouching,
        Jumping,
        JumpingToFalling,
        Falling,
        Attacking,
        Landing,
        Climbing,
        Hurt,
        Dead,
        Ending
    };
    private PlayerStates m_PlayerState = 0;
    #endregion

    private PlayerStates m_DNIState = 0;
    private bool m_NotDead = true;

    private AudioClip m_BigLanding, m_Landing;

    //animation flipper variable holder
    private int m_Direction = 1;

    [SerializeField] private Transform m_RaycastPosition;
    [SerializeField] private LayerMask m_GroundLayer;

    #region holding variables
    private PlayerStates m_DefaultState = PlayerStates.Idle;
    #endregion

    private void Awake()
    {
        m_SR = GetComponent<SpriteRenderer>();
        m_BC = GetComponent<BoxCollider2D>();

        m_RB = gameObject.transform.root.GetComponent<Rigidbody2D>();
        m_HealthComponent = gameObject.transform.root.GetComponent<HealthComponent>();
        m_CharacterHandling = gameObject.transform.root.GetComponent<CharacterHandling>();
    }

    private void Start()
    {
        //load playerSO
        m_PlayerSO = Resources.Load<Player>("SOs/Player");
        m_PlayerSO.m_AudioClips = Resources.LoadAll<AudioClip>("SoundEffects");
        m_PlayerSO.m_Animator = m_Animator;
        m_PlayerSO.m_AudioSource = m_AudioSource;
        m_PlayerSO.m_Camera = Camera.main;

        m_RunningMain = m_RunningParticleSystem.main;
        m_LandingMain = m_LandingParticleSystem.main;
        m_JumpingMain = m_JumpingParticleSystem.main;

        foreach (AudioClip audioClips in m_PlayerSO.m_AudioClips)
        {
            if (audioClips.name == "Big Landing")
            {
                m_BigLanding = audioClips;
            }
            else if (audioClips.name == "Land")
            {
                m_Landing = audioClips;
            }
        }

        //prevent unwanted particle effects
        m_RunningParticleSystem.Stop();
        m_LandingParticleSystem.Stop();
        m_JumpingParticleSystem.Stop();

        m_HealthComponent.OnDamaged += Handle_OnHealthDamage;
        m_HealthComponent.OnDead += Handle_OnPlayerDead;

        m_PlayerSO.PlayAnimation("Idle");
        StartCoroutine(FindDefaultStates());
    }

    private void OnDestroy()
    {
        m_HealthComponent.OnDamaged -= Handle_OnHealthDamage;
        m_HealthComponent.OnDead -= Handle_OnPlayerDead;
    }

    private void Handle_OnHealthDamage(MonoBehaviour causer, float currentHealth, float maxHealth, float inboundDamage)
    {
        if (inboundDamage > 0)
        {
            ApplyJuice(PlayerStates.Hurt);
            DoNotInterrupt(PlayerStates.Hurt);
        }
        else
        {
            StartCoroutine(m_PlayerSO.Flash(m_SR, Color.lawnGreen, 0.1f));
        }
    }
    private void Handle_OnPlayerDead(MonoBehaviour causer)
    {
        m_NotDead = false;

        ApplyJuice(PlayerStates.Dead);
        DoNotInterrupt(PlayerStates.Dead);
    }

    public void ApplyJuice(PlayerStates playerState)
    {
        //can the current state be interrupted?
        if (m_DNIState > playerState)
        {
            if (m_PlayerState > playerState && !(m_PlayerState == PlayerStates.Falling && playerState == PlayerStates.Jumping))
                return;
        }

        CheckJuice(playerState);
    }
    public void ApplyDefaultJuice(PlayerStates playerState)
    {
        if (m_DNIState == playerState)
        {
            if (playerState == PlayerStates.Falling)
                Camera.main.GetComponent<AudioSource>().PlayOneShot(m_Landing);

            m_DNIState = 0;
            CheckJuice(m_DefaultState);
        }
    }
    private void CheckJuice(PlayerStates playerState)
    {
        switch (playerState)
        {
            case PlayerStates.Ending:
                DisableMovement();
                m_PlayerSO.PlayAnimation("Ending");
                StartCoroutine(m_PlayerSO.ZoomCamera(2, 4));
                break;
            case PlayerStates.Dead:
                DisableMovement();
                m_PlayerSO.PlayAnimation("Death");
                m_PlayerSO.StopSound();
                m_PlayerSO.PlaySound("Dead");
                m_PlayerSO.PlaySound("Death Cinematic");
                StartCoroutine(m_PlayerSO.WarpTime(0.5f, 0.5f));
                StartCoroutine(m_PlayerSO.ZoomCamera(2, 2));
                break;
            case PlayerStates.Hurt:
                m_PlayerSO.PlayAnimation("Hurt");
                m_PlayerSO.StopSound();
                m_PlayerSO.PlaySound("Hurt");
                StartCoroutine(m_PlayerSO.Flash(m_SR, Color.red, 0.1f));
                StartCoroutine(m_PlayerSO.CameraShake(0.1f, 0.2f));
                break;
            case PlayerStates.Climbing:
                m_PlayerSO.PlayAnimation("Ladder");
                break;
            case PlayerStates.Landing:
                m_PlayerSO.PlayAnimation("CrouchLanding");
                m_PlayerSO.StopSound();
                Camera.main.GetComponent<AudioSource>().Stop();
                Camera.main.GetComponent<AudioSource>().PlayOneShot(m_BigLanding);
                m_LandingParticleSystem.Play();
                break;
            case PlayerStates.Attacking:
                m_PlayerSO.StopSound();
                if (m_RB.linearVelocityX != 0)
                {
                    m_PlayerSO.PlayAnimation("Dash-Attack");
                    m_PlayerSO.PlaySound("Sword Slash Dash");
                }
                else
                {
                    m_PlayerSO.PlayAnimation("Attack");
                    m_PlayerSO.PlaySound("Sword Slash");
                }
                m_PlayerSO.PlaySound("Grunt");
                m_RunningParticleSystem.Play(true);
                break;
            case PlayerStates.Falling:
                m_PlayerSO.PlayAnimation("Fall");
                m_PlayerSO.StopSound();
                StopParticleSystem();
                break;
            case PlayerStates.JumpingToFalling:
                m_PlayerSO.PlayAnimation("JumptoFall");
                break;
            case PlayerStates.Jumping:
                m_PlayerSO.PlayAnimation("jump");
                m_PlayerSO.StopSound();
                m_PlayerSO.PlaySound("Jump");
                StopParticleSystem();
                m_JumpingParticleSystem.Play(true);
                break;
            case PlayerStates.EndCrouching:
                m_PlayerSO.PlayAnimation("CrouchEnd");
                break;
            case PlayerStates.Crouching:
                m_PlayerSO.PlayAnimation("Croush");
                m_PlayerSO.StopSound();
                m_PlayerSO.PlaySound("Running");
                m_RunningParticleSystem.Play(true);
                break;
            case PlayerStates.StartCrouching:
                m_PlayerSO.PlayAnimation("CrouchStart");
                break;
            case PlayerStates.Walking:
                m_PlayerSO.PlayAnimation("Run");
                m_PlayerSO.PlaySound("Running");
                m_RunningParticleSystem.Play(true);
                break;
            default:
                m_PlayerSO.PlayAnimation("Idle");
                m_PlayerSO.StopSound();
                StopParticleSystem();
                break;
        }
        m_PlayerState = playerState;
    }
    public void AnimationDoNotInterrupt(PlayerStates playerState) { DoNotInterrupt(playerState); }
    public void DoNotInterrupt(PlayerStates playerState)
    {
        if (m_DNIState < playerState)
            m_DNIState = playerState;
    }

    bool m_Interacting = false;
    public void IsInteracting() => m_Interacting = true;
    public void ApplyHitStop()
    {
        if (m_Interacting)
        {
            m_Interacting = false;
            StartCoroutine(m_PlayerSO.HitStop());
        }
    }

    private void StopParticleSystem()
    {
        m_RunningParticleSystem.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }

    public void CameraShake()
    {
        DisableMovement();
        StartCoroutine(m_PlayerSO.CameraShake(1, 2));
    }

    public void DisableMovement()
    {
        m_CharacterHandling.OnDisable();
        StartCoroutine(EnableMovement());
    }
    private IEnumerator EnableMovement()
    {
        yield return new WaitForSeconds(1.4f);

        if (m_NotDead && m_PlayerState != PlayerStates.Ending)
        {
            ApplyDefaultJuice(PlayerStates.Landing);
            m_CharacterHandling.OnEnable();
        }
    }

    private bool m_Flipped = false;
    private int m_PSRunRotation = 180;
    public void FlipSprite(int direction)
    {
        //changes sprite when necessary
        if (m_Direction == direction)
            return;

        m_Direction = direction;

        m_Flipped = !m_Flipped;
        m_SR.flipX = m_Flipped;

        gameObject.transform.localPosition = new Vector3(
            gameObject.transform.localPosition.x * -1, gameObject.transform.localPosition.y, gameObject.transform.localPosition.z);
        m_BC.offset = new Vector2(m_BC.offset.x * -1, m_BC.offset.y);

        //change particle system
        m_RunningParticleSystem.gameObject.transform.localPosition = new Vector3(
            m_RunningParticleSystem.gameObject.transform.localPosition.x * -1, m_RunningParticleSystem.gameObject.transform.localPosition.y, m_RunningParticleSystem.gameObject.transform.localPosition.z);
        m_RunningParticleSystem.gameObject.transform.eulerAngles = new Vector3(
            m_RunningParticleSystem.gameObject.transform.eulerAngles.x, m_RunningParticleSystem.gameObject.transform.eulerAngles.y + m_PSRunRotation, m_RunningParticleSystem.gameObject.transform.eulerAngles.z);
        m_PSRunRotation *= -1;
    }

    private bool m_IsOnLand = false;
    private Collider2D m_LandingObject;
    private IEnumerator FindDefaultStates()
    {
        while (m_NotDead)
        {
            if (!CharacterMovement.m_IsMoveActive)
                m_DefaultState = PlayerStates.Idle;
            else
                m_DefaultState = PlayerStates.Walking;

            if (CharacterMovement.m_IsCrouched)
                m_DefaultState = PlayerStates.StartCrouching;

            m_LandingObject = Physics2D.OverlapBox(m_RaycastPosition.position, new Vector2(0.85f, 0.25f), 0f, m_GroundLayer);
            if (m_LandingObject)
            {
                m_IsOnLand = m_LandingObject.tag == "Land";
                if (m_IsOnLand)
                {
                    //green
                    m_RunningMain.startColor = new ParticleSystem.MinMaxGradient(new Color(0.2946333f, 0.4528302f, 0.2840869f), new Color(0.1268245f, 0.2830189f, 0.1922496f));
                    m_LandingMain.startColor = new ParticleSystem.MinMaxGradient(new Color(0.2946333f, 0.4528302f, 0.2840869f), new Color(0.1268245f, 0.2830189f, 0.1922496f));
                    m_JumpingMain.startColor = new ParticleSystem.MinMaxGradient(new Color(0.2946333f, 0.4528302f, 0.2840869f), new Color(0.1268245f, 0.2830189f, 0.1922496f));
                }
                else
                {
                    //brown
                    m_RunningMain.startColor = new ParticleSystem.MinMaxGradient(new Color(0.4716981f, 0.3388737f, 0.2247241f), new Color(0.2823530f, 0.1890769f, 0.1254902f));
                    m_LandingMain.startColor = new ParticleSystem.MinMaxGradient(new Color(0.4716981f, 0.3388737f, 0.2247241f), new Color(0.2823530f, 0.1890769f, 0.1254902f));
                    m_JumpingMain.startColor = new ParticleSystem.MinMaxGradient(new Color(0.4716981f, 0.3388737f, 0.2247241f), new Color(0.2823530f, 0.1890769f, 0.1254902f));
                }
            }

            yield return null;
        }
    }

    private Coroutine C_Suicide;
    public void Suicide(int no)
    {
        if (no == 0)
        {
            //started
            C_Suicide = StartCoroutine(m_PlayerSO.CameraShake(0.3f, 0.8f));
        }
        else if (no == 1)
        {
            //canceled
            if (C_Suicide != null)
            {
                StopCoroutine(C_Suicide);
                C_Suicide = null;
            }
        }
        else if (no == 2)
        {
            //performed
            m_HealthComponent.ApplyDamage(m_HealthComponent.GetMaxHealth(), this);
            m_PlayerSO.PlaySound("Suicide");
        }
    }
}
