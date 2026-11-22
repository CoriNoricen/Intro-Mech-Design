using System.Collections;
using UnityEngine;

public class CharacterController : CharacterInit
{
    private HealthComponent m_HealthComponent;
    private GameObject m_Background;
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
        if (inboundDamage <= 0)
            return;

        if (causer.gameObject.transform.position.x < gameObject.transform.position.x)
            gameObject.GetComponent<Rigidbody2D>().linearVelocity = new Vector3(5, 1);
        else
            gameObject.GetComponent<Rigidbody2D>().linearVelocity = new Vector3(-5, 1);

        if (causer.gameObject.TryGetComponent<SpikeTrap>(out var spikeTrap))
        {
            if (spikeTrap.m_CauseRespawn)
            {
                StartCoroutine(Respawn());
            }
        }
    }

    private IEnumerator Respawn()
    {
        yield return new WaitForSeconds(0.2f);

        //set variables for background offset
        if (m_Background == null)
            m_Background = GameObject.FindGameObjectWithTag("Background");
        float offset = gameObject.transform.position.x - m_HealthComponent.GetRespawnPoint().x;

        //respawn player and offset background
        gameObject.transform.position = m_HealthComponent.GetRespawnPoint();
        gameObject.GetComponent<Rigidbody2D>().linearVelocity = Vector3.zero;
        m_Background.transform.position = new Vector3(
            m_Background.transform.position.x - offset, m_Background.transform.position.y, m_Background.transform.position.z);
    }

    private void Handle_OnPlayerDead(MonoBehaviour causer)
    {
        StartCoroutine(Manager.InvokeChangeScene(m_AddedScenes, m_RemovedScenes));
    }
}
