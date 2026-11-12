using UnityEngine;

public class SpikeTrap : MonoBehaviour
{
    [SerializeField] private float m_Damage;
    public bool m_CauseRespawn = false;

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent<HealthComponent>(out var healthComponent))
        {
            healthComponent.ApplyDamage(m_Damage, this);
        }
    }
}
