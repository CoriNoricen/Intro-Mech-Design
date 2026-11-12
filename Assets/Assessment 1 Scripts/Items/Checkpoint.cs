using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
         if (collision.gameObject.transform.root.TryGetComponent<HealthComponent>(out var health))
        {
            health.SetRespawnPoint(health.gameObject.transform.position);
        }
    }
}
