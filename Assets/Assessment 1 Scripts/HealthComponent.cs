using System;
using Unity.VisualScripting;
using UnityEngine;

public class HealthComponent : MonoBehaviour
{
    public event Action<float, float, float> OnDamaged;
    public event Action<MonoBehaviour> OnDead;

    [SerializeField] private float m_MaxHealth = 1;
    private float m_CurrentHealth;


    //[SerializeField] private Vector3 m_RespawnLocation;
    public static Vector3 m_RespawnLocation = Vector3.zero;

    private void Start()
    {
        m_CurrentHealth = m_MaxHealth;
    }

    public void ApplyDamage(float damage, MonoBehaviour causer)
    {
        float change = Mathf.Min(m_CurrentHealth, damage);
        m_CurrentHealth -= change;

        OnDamaged?.Invoke(m_CurrentHealth, m_MaxHealth, damage);
        if (m_CurrentHealth == 0) { OnDead?.Invoke(causer); }
    }
}
