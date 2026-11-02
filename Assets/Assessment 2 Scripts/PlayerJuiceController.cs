using System.Collections;
using UnityEngine;

public class PlayerJuiceController : MonoBehaviour
{
    private static Entities m_PlayerSO;
    private SpriteRenderer m_SR;
    private BoxCollider2D m_BC;

    //animation flipper variable holder
    private int m_Direction = 1;

    #region holding variables
    private static string m_PrimaryAnimation = "Idle";
    private static string m_SecondaryAnimation = "";
    #endregion

    private void Awake()
    {
        m_SR = GetComponent<SpriteRenderer>();
        m_BC = GetComponent<BoxCollider2D>();
    }

    private void Start()
    {
        m_PlayerSO = Resources.Load<Entities>("Player");

        m_PlayerSO.m_Animator = GetComponent<Animator>();
        m_PlayerSO.PlayAnimation("Idle");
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

    public void ApplyJuice(string animation)
    {
        m_PlayerSO.PlayAnimation(animation);
    }

    public void ApplyJuice()
    {
        if (m_SecondaryAnimation != "")
            ApplyJuice(m_SecondaryAnimation);
        else
            ApplyJuice(m_PrimaryAnimation);
    }

    public void HoldPrimaryJuice(string animation)
    {
        m_PrimaryAnimation = animation;
    }

    public void HoldSecondaryJuice(string animation)
    {
        m_SecondaryAnimation = animation;
    }

    bool m_Interacting = false;
    public void IsInteracting()
    {
        m_Interacting = true;
    }
    public void ApplyHitStop()
    {
        if (m_Interacting)
        {
            m_Interacting = false;
            StartCoroutine(m_PlayerSO.HitStop());
        }
    }

    #region Animation Events
    public void ChangeToCrouch()
    {
        m_PlayerSO.PlayAnimation("Croush");
    }
    public void ReapplyJuice()
    {
        ApplyJuice(m_PrimaryAnimation);
    }
    #endregion
}
