using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;

public class SecretItem : MonoBehaviour, IInteractable
{
    public static event Action OnAllCollected;

    private bool m_Activated = false;
    private static int m_NumActivated, m_TotalNum;

    private ParticleSystem m_ParticleSystem;
    [SerializeField] private SpriteRenderer m_Glow;
    [SerializeField] private AudioClip m_SoundEffect;

    private void Awake()
    {
        m_ParticleSystem = GetComponentInChildren<ParticleSystem>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_TotalNum++;

        m_ParticleSystem.Stop();
    }

    private void OnDestroy()
    {
        m_TotalNum = 0;
        m_NumActivated = 0;
    }

    public void Interact(GameObject interactor)
    {
        if (m_Activated)
            return;

        m_Activated = true;

        m_ParticleSystem.Play();
        Camera.main.GetComponent<AudioSource>().PlayOneShot(m_SoundEffect);
        StartCoroutine(LoseGlow());

        StartCoroutine(CameraShake(0.5f, 3));

        Tilemap t = GameObject.FindGameObjectWithTag("Land").GetComponent<Tilemap>();
        StartCoroutine(Flash(t, Color.lightBlue, 0.3f));

        m_NumActivated++;
        if (m_NumActivated == m_TotalNum)
            OnAllCollected?.Invoke();
    }

    private IEnumerator LoseGlow()
    {
        yield return new WaitForSeconds(1.5f);
        while (m_Glow.color.a >= 0.1f)
        {
            m_Glow.color = new Color(m_Glow.color.r, m_Glow.color.g, m_Glow.color.b, Mathf.Lerp(m_Glow.color.a, 0, Time.deltaTime * 3));
        }
    }

    public IEnumerator Flash(Tilemap sprite, Color colour, float duration, bool decreasingTime = false)
    {
        sprite.color = colour;
        yield return new WaitForSeconds(duration);
        sprite.color = Color.white;
    }

    public IEnumerator CameraShake(float strength, float duration)
    {
        Vector3 pos = Camera.main.GetComponent<CameraTracker>().FindPlayerPos();
        Vector3 originalPos = new Vector3(pos.x, pos.y, Camera.main.transform.position.z);
        float elapsed = 0.0f;

        Camera.main.transform.position = originalPos;
        while (elapsed < duration)
        {
            float x = UnityEngine.Random.Range(-1f, 1f) * strength * ((duration - elapsed) / duration);
            float y = UnityEngine.Random.Range(-1f, 1f) * strength * ((duration - elapsed) / duration);

            Camera.main.transform.position = new Vector3(originalPos.x + x, originalPos.y + y, originalPos.z);

            elapsed += Time.deltaTime;
            yield return null;
        }

        Camera.main.transform.position = originalPos;
    }
}
