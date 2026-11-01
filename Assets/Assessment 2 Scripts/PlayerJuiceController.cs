using System.Collections;
using UnityEngine;

public class PlayerJuiceController : MonoBehaviour
{
    private static Entities m_PlayerSO;

    #region holding variables
    private static string m_Animation = "";
    #endregion

    private void Start()
    {
        m_PlayerSO = Resources.Load<Entities>("Player");

        m_PlayerSO.m_Animator = gameObject.transform.root.GetComponentInChildren<Animator>();
        m_PlayerSO.PlayAnimation("Idle");
    }

    public void ApplyJuice(string animation)
    {
        m_PlayerSO.PlayAnimation(animation);
    }

    public void ApplyJuice()
    {
        ApplyJuice(m_Animation);
    }

    public void HoldJuice(string animation)
    {
        m_Animation = animation;
    }
}
