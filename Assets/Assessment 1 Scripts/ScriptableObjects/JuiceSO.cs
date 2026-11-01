using System;
using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "JuiceSO", menuName = "Scriptable Objects/JuiceSO")]
public class JuiceSO : ScriptableObject
{
    private int m_AnimNo = -1;
    public Animator m_Animator = null;

    private int m_SoundNo = -1;
    public AudioSource[] m_AudioSources;

    private int m_PartNo = -1;
    public ParticleSystem[] m_ParticleSystems;

    public float m_HitStopDuration = 0.1f;


    public void PlayAnimation(int animationNo)
    {
        Debug.Log(m_Animator.GetCurrentAnimatorClipInfoCount(m_Animator.layerCount - 1));
        try
        {
            m_Animator.Play(animationNo);
        }
        catch (Exception ex)
        {
            Debug.Log(ex);
        }
    }

    public void PlaySound(int soundNo)
    {
        if (m_SoundNo != -1)
            m_AudioSources[soundNo].Stop();

        m_AudioSources[soundNo].Play();
    }

    public void PlayParticle(int particleNo)
    {
        if (m_PartNo != -1)
            m_ParticleSystems[particleNo].Stop();

        m_ParticleSystems[particleNo].Play();
    }

    public IEnumerator CameraShake(float strength, float duration)
    {
        Vector3 originalPos = Camera.main.transform.localPosition;
        float elapsed = 0.0f;

        while (elapsed < duration)
        {
            float x = UnityEngine.Random.Range(-1f, 1f) * strength;
            float y = UnityEngine.Random.Range(-1f, 1f) * strength;

            Camera.main.transform.localPosition = new Vector3(originalPos.x + x, originalPos.y + y, originalPos.z);

            elapsed += Time.deltaTime;
            yield return null;
        }

        Camera.main.transform.localPosition = originalPos;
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
