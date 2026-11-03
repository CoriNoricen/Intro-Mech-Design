using System.Collections;
using UnityEngine;

public class PlayerJuiceController : MonoBehaviour
{
    private static Player m_PlayerSO;
    [SerializeField] private Animator m_Animator;
    [SerializeField] private AudioSource m_AudioSource;

    private SpriteRenderer m_SR;
    private BoxCollider2D m_BC;
    private Rigidbody2D m_RB;
    private HealthComponent m_HealthComponent;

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
        Climbing,
        Hurt,
        Dead,
    };
    private PlayerStates m_PlayerState = 0;
    #endregion

    private PlayerStates m_DNIState = 0;
    private bool m_NotDead = true;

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
    }

    private void Start()
    {
        //load playerSO
        m_PlayerSO = Resources.Load<Player>("SOs/Player");
        m_PlayerSO.m_AudioClips = Resources.LoadAll<AudioClip>("SoundEffects");
        m_PlayerSO.m_Animator = m_Animator;
        m_PlayerSO.m_AudioSource = m_AudioSource;
        m_PlayerSO.m_Camera = Camera.main;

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

    private void Handle_OnHealthDamage(float currentHealth, float maxHealth, float inboundDamage)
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
            if (m_PlayerState > playerState)
                return;
        }

        CheckJuice(playerState);
    }
    public void ApplyDefaultJuice(PlayerStates playerState)
    {
        if (m_DNIState == playerState)
        {
            m_DNIState = 0;
            CheckJuice(m_DefaultState);
        }
    }
    private void CheckJuice(PlayerStates playerState)
    {
        switch (playerState)
        {
            case PlayerStates.Dead:
                m_PlayerSO.PlayAnimation("Death");
                break;
            case PlayerStates.Hurt:
                m_PlayerSO.PlayAnimation("Hurt");
                break;
            case PlayerStates.Climbing:
                m_PlayerSO.PlayAnimation("Ladder");
                break;
            case PlayerStates.Attacking:
                m_PlayerSO.PlayAnimation("Attack");
                m_PlayerSO.StopSound();
                m_PlayerSO.PlaySound(4);
                break;
            case PlayerStates.Falling:
                m_PlayerSO.PlayAnimation("Fall");
                break;
            case PlayerStates.JumpingToFalling:
                m_PlayerSO.PlayAnimation("JumptoFall");
                break;
            case PlayerStates.Jumping:
                m_PlayerSO.PlayAnimation("jump");
                m_PlayerSO.StopSound();
                m_PlayerSO.PlaySound(1);
                break;
            case PlayerStates.EndCrouching:
                m_PlayerSO.PlayAnimation("CrouchEnd");
                break;
            case PlayerStates.Crouching:
                m_PlayerSO.PlayAnimation("Croush");
                break;
            case PlayerStates.StartCrouching:
                m_PlayerSO.PlayAnimation("CrouchStart");
                break;
            case PlayerStates.Walking:
                m_PlayerSO.PlayAnimation("Run");
                m_PlayerSO.PlaySound(3);
                break;
            default:
                m_PlayerSO.PlayAnimation("Idle");
                m_PlayerSO.StopSound();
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

    private bool m_Flipped = false;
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
