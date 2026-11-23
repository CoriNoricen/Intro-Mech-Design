using System;
using System.Collections;
using System.Runtime.InteropServices.WindowsRuntime;
using Unity.VisualScripting;
using UnityEngine;

public class HealthComponent : MonoBehaviour
{
    public event Action<MonoBehaviour, float, float, float> OnDamaged;
    public event Action<MonoBehaviour> OnDead;

    [SerializeField] private float m_MaxHealth = 1;
    private float m_CurrentHealth;
    private bool m_IsInvincible = false;


    //[SerializeField] private Vector3 m_RespawnLocation;
    private static Vector3 m_RespawnLocation = new Vector3(0, 1, 0);

    private void Start()
    {
        m_CurrentHealth = m_MaxHealth;
    }

    public float GetMaxHealth() { return m_MaxHealth; }

    public void ApplyDamage(float damage, MonoBehaviour causer)
    {
        if (m_IsInvincible)
            return;

        float change = m_CurrentHealth - damage;
        m_CurrentHealth = Mathf.Clamp(change, 0, m_MaxHealth);

        if (m_CurrentHealth == 0) { OnDead?.Invoke(causer); StartCoroutine(Invincibility(2.5f)); m_RespawnLocation = new Vector3(0, 1, 0); }
        else { OnDamaged?.Invoke(causer, m_CurrentHealth, m_MaxHealth, damage); StartCoroutine(Invincibility(0.5f)); }
    }

    private IEnumerator Invincibility(float duration)
    {
        m_IsInvincible = true;
        yield return new WaitForSeconds(duration);
        m_IsInvincible = false;
    }

    public Vector3 GetRespawnPoint() { return m_RespawnLocation; }
    public void SetRespawnPoint(Vector3 dir) { m_RespawnLocation = dir; }

    //won't need once menus initialised
    public void ResetHealth() { m_CurrentHealth = m_MaxHealth; }
}
