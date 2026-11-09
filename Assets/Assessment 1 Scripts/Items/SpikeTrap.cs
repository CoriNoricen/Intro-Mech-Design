using UnityEngine;

public class SpikeTrap : MonoBehaviour
{
    [SerializeField] private float m_Damage;

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent<HealthComponent>(out var healthComponent))
        {
            healthComponent.ApplyDamage(m_Damage, this);
        }
    }
}
