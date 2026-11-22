using System.Collections;
using UnityEngine;

public class HealingItem : MonoBehaviour
{
    [SerializeField] private AudioClip m_HealingItem;
    [SerializeField] private GameObject m_Self;
    private Vector3 StartHeight;
    private bool m_IsMoving = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartHeight = transform.position;
        StartCoroutine(Move());
    }

    private IEnumerator Move()
    {
        while (m_IsMoving)
        {
            yield return new WaitForFixedUpdate();

            transform.position = new Vector3(transform.position.x, StartHeight.y + (Mathf.Sin(Time.time * 3) / 6), transform.position.z);

            transform.eulerAngles = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y + Time.deltaTime * 190, transform.eulerAngles.z);
            if (transform.eulerAngles.y > 360)
                transform.eulerAngles = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y - 360, transform.eulerAngles.z);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.root.tag != "Player")
            return;

        if (collision.transform.root.TryGetComponent<HealthComponent>(out var health))
        {
            health.ApplyDamage(-1, this);
            Camera.main.GetComponent<AudioSource>().PlayOneShot(m_HealingItem);

            m_IsMoving = false;
            m_Self.SetActive(false);
        }
    }
}
