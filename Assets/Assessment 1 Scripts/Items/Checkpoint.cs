using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private AudioClip m_SoundEffect;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.transform.root.TryGetComponent<HealthComponent>(out var health))
        {
            Camera.main.GetComponent<AudioSource>().PlayOneShot(m_SoundEffect);
            health.SetRespawnPoint(health.gameObject.transform.position);
        }
    }
}
