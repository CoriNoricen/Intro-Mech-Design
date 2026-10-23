using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("good try");
         if (collision.gameObject.transform.root.TryGetComponent<HealthComponent>(out var health))
        {
            Debug.Log("Better try");
            health.SetRespawnPoint(gameObject.transform.position);
        }
    }
}
