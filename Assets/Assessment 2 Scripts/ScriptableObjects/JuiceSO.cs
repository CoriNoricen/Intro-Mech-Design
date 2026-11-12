using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;

[CreateAssetMenu(fileName = "JuiceSO", menuName = "Scriptable Objects/JuiceSO")]
public class JuiceSO : ScriptableObject
{
    public Animator m_Animator = null;

    private int m_SoundNo = -1;
    public AudioSource m_AudioSource;
    public AudioClip[] m_AudioClips;

    private int m_PartNo = -1;
    public ParticleSystem[] m_ParticleSystems;

    public float m_HitStopDuration = 0.1f;


    public void PlayAnimation(string animationName)
    {
        if (m_Animator != null)
            m_Animator.Play(animationName);
    }

    public void PlaySound(string soundName, bool looping = true)
    {
        m_AudioSource.loop = looping;

        foreach (AudioClip ac in m_AudioClips)
        {
            if (ac.name == soundName)
            {
                m_AudioSource.PlayOneShot(ac);
                return;
            }
        }
    }

    public void StopSound()
    {
        m_AudioSource.Stop();
    }

    public void PlayParticle(int particleNo)
    {
        if (m_PartNo != -1)
            m_ParticleSystems[particleNo].Stop();

        m_ParticleSystems[particleNo].Play();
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

    public IEnumerator WarpTime(float newTime, float duration)
    {
        float time = Time.timeScale;
        Time.timeScale = newTime;

        yield return new WaitForSecondsRealtime(duration);

        Time.timeScale = time;
    }

    public IEnumerator HitStop()
    {
        float time = Time.timeScale;
        Time.timeScale = 0.0f;

        yield return new WaitForSecondsRealtime(m_HitStopDuration);

        Time.timeScale = time;
    }

    public IEnumerator Flash(SpriteRenderer sprite, Color colour, float duration, bool decreasingTime = false)
    {
        if (!decreasingTime)
        {
            sprite.color = colour;
            yield return new WaitForSeconds(duration);
            sprite.color = Color.white;
        }
        else
            while (duration > 0)
            {
                sprite.color = colour;
                yield return new WaitForSeconds(duration);
                sprite.color = Color.white;

                duration -= Time.deltaTime;
            }
    }
}
