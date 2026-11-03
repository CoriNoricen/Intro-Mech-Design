using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class HealthComponent : MonoBehaviour
{
    public event Action<float, float, float> OnDamaged;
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

    public void ApplyDamage(float damage, MonoBehaviour causer)
    {
        if (m_IsInvincible)
            return;

        float change = Mathf.Min(m_CurrentHealth, damage);
        m_CurrentHealth -= change;

        if (m_CurrentHealth == 0) { OnDead?.Invoke(causer); }
        else { OnDamaged?.Invoke(m_CurrentHealth, m_MaxHealth, damage); }

        StartCoroutine(Invincibility());
    }

    private IEnumerator Invincibility()
    {
        m_IsInvincible = true;
        yield return new WaitForSeconds(1);
        m_IsInvincible = false;
    }

    public Vector3 GetRespawnPoint() { return m_RespawnLocation; }
    public void SetRespawnPoint(Vector3 dir) { m_RespawnLocation = dir; }

    //won't need once menus initialised
    public void ResetHealth() { m_CurrentHealth = m_MaxHealth; }
}
