using UnityEngine;

public class CharacterController : CharacterInit
{
    private HealthComponent m_HealthComponent;
    private string[] m_AddedScenes = { "Lose Scene" };
    private string[] m_RemovedScenes = { "Level Scene", "Player Scene", "UI Scene" };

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
        //gameObject.transform.position = m_HealthComponent.GetRespawnPoint();
        //gameObject.GetComponent<Rigidbody2D>().linearVelocity = Vector3.zero;

        if (causer.gameObject.transform.position.x < gameObject.transform.position.x)
            gameObject.GetComponent<Rigidbody2D>().linearVelocity = new Vector3(5, 1);
        else
            gameObject.GetComponent<Rigidbody2D>().linearVelocity = new Vector3(-5, 1);
    }

    private void Handle_OnPlayerDead(MonoBehaviour causer)
    {
        StartCoroutine(Manager.InvokeChangeScene(m_AddedScenes, m_RemovedScenes));
    }
}
