using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;

public class RelaxedSemiSolid : MonoBehaviour, IPhaseable
{
    [SerializeField] private float m_WaitTime = 0.4f;
    private BoxCollider2D m_Collider;
    private Coroutine m_CPhased;
    [SerializeField] private AudioClip m_SoundEffect;

    private void Awake()
    {
        m_Collider = GetComponent<BoxCollider2D>();
    }

    public void RemoveCollision(GameObject interactor)
    {
        Camera.main.GetComponent<AudioSource>().PlayOneShot(m_SoundEffect);
        if (m_CPhased == null)
            m_CPhased = StartCoroutine(C_ChangeCollision());
    }

    private IEnumerator C_ChangeCollision()
    {
        m_Collider.enabled = false;
        yield return new WaitForSeconds(m_WaitTime);
        m_Collider.enabled = true;

        m_CPhased = null;
    }
}
