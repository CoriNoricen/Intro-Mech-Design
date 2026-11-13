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
    [SerializeField] private ParticleSystem m_RunningParticle, m_LandingParticleSystem;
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

    private AudioClip m_BigLanding;

    //animation flipper variable holder
    private int m_Direction = 1;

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

        foreach (AudioClip audioClips in m_PlayerSO.m_AudioClips)
            if (audioClips.name == "Big Landing")
            {
                m_BigLanding = audioClips;
                break;
            }

        //prevent unwanted particle effects
        m_RunningParticle.Stop();
        m_LandingParticleSystem.Stop();

        m_HealthComponent.OnDamaged += Handle_OnHealthDamage;
        m_HealthComponent.OnDead += Handle_OnPlayerDead;

        m_PlayerSO.PlayAnimation("Idle");
        StartCoroutine(FindDefaultState());
    }

    private void OnDestroy()
    {
        m_HealthComponent.OnDamaged -= Handle_OnHealthDamage;
        m_HealthComponent.OnDead -= Handle_OnPlayerDead;
    }

    private void Handle_OnHealthDamage(MonoBehaviour causer, float currentHealth, float maxHealth, float inboundDamage)
    {
        ApplyJuice(PlayerStates.Hurt);
        DoNotInterrupt(PlayerStates.Hurt);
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
                m_PlayerSO.PlaySound("Land");

            m_DNIState = 0;
            CheckJuice(m_DefaultState);
        }
    }
    private void CheckJuice(PlayerStates playerState)
    {
        switch (playerState)
        {
            case PlayerStates.Ending:
                m_PlayerSO.PlayAnimation("Ending");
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
                break;
            case PlayerStates.Climbing:
                m_PlayerSO.PlayAnimation("Ladder");
                break;
            case PlayerStates.Landing:
                m_PlayerSO.PlayAnimation("CrouchLanding");
                m_PlayerSO.StopSound();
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
                m_RunningParticle.Play(true);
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
                break;
            case PlayerStates.EndCrouching:
                m_PlayerSO.PlayAnimation("CrouchEnd");
                break;
            case PlayerStates.Crouching:
                m_PlayerSO.PlayAnimation("Croush");
                m_PlayerSO.StopSound();
                m_PlayerSO.PlaySound("Running");
                m_RunningParticle.Play(true);
                break;
            case PlayerStates.StartCrouching:
                m_PlayerSO.PlayAnimation("CrouchStart");
                break;
            case PlayerStates.Walking:
                m_PlayerSO.PlayAnimation("Run");
                m_PlayerSO.PlaySound("Running");
                m_RunningParticle.Play(true);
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
        m_RunningParticle.Stop(true, ParticleSystemStopBehavior.StopEmitting);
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
        ApplyDefaultJuice(PlayerStates.Landing);
        m_CharacterHandling.OnEnable();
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
        m_RunningParticle.gameObject.transform.localPosition = new Vector3(
            m_RunningParticle.gameObject.transform.localPosition.x * -1, m_RunningParticle.gameObject.transform.localPosition.y, m_RunningParticle.gameObject.transform.localPosition.z);
        m_RunningParticle.gameObject.transform.eulerAngles = new Vector3(
            m_RunningParticle.gameObject.transform.eulerAngles.x, m_RunningParticle.gameObject.transform.eulerAngles.y + m_PSRunRotation, m_RunningParticle.gameObject.transform.eulerAngles.z);
        m_PSRunRotation *= -1;
    }

    private IEnumerator FindDefaultState()
    {
        while (m_NotDead)
        {
            if (!CharacterMovement.m_IsMoveActive)
                m_DefaultState = PlayerStates.Idle;
            else
                m_DefaultState = PlayerStates.Walking;

            if (CharacterMovement.m_IsCrouched)
                m_DefaultState = PlayerStates.StartCrouching;

            yield return null;
        }
    }
}
