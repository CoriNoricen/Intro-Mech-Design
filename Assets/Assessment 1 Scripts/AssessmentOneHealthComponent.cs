using System;
using Unity.VisualScripting;
using UnityEngine;

public class AssessmentOneHealthComponent : MonoBehaviour
{
    public event Action<float, float, float> OnDamaged;
    public event Action<MonoBehaviour> OnDead;

    [SerializeField] private float m_MaxHealth = 1;
    private float m_CurrentHealth;


    //[SerializeField] private Vector3 m_RespawnLocation;
    private static Vector3 m_RespawnLocation = new Vector3(0, 1, 0);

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

    public Vector3 GetRespawnPoint() { return m_RespawnLocation; }
    public void SetRespawnPoint(Vector3 dir) { m_RespawnLocation = dir; }
}
