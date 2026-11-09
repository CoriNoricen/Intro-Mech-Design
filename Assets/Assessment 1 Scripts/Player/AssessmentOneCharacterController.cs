using UnityEngine;

public class AssessmentOneCharacterController : MonoBehaviour
{
    private HealthComponent m_HealthComponent;

    private void Awake()
    {
        m_HealthComponent = GetComponent<HealthComponent>();
        Debug.Assert(m_HealthComponent != null);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_HealthComponent.OnDamaged += Handle_OnHealthDamage;
        m_HealthComponent.OnDead += Handle_OnPlayerDead;
    }

    private void OnDestroy()
    {
        m_HealthComponent.OnDamaged -= Handle_OnHealthDamage;
        m_HealthComponent.OnDead -= Handle_OnPlayerDead;
    }

    private void Handle_OnHealthDamage(MonoBehaviour causer, float currentHealth, float maxHealth, float inboundDamage)
    {

    }

    private void Handle_OnPlayerDead(MonoBehaviour causer)
    {
        m_HealthComponent.ResetHealth();

        gameObject.transform.position = m_HealthComponent.GetRespawnPoint();
        gameObject.GetComponent<Rigidbody2D>().linearVelocity = Vector3.zero;
    }
}
