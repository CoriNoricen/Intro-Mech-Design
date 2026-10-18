using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;

public class RelaxedSemiSolid : MonoBehaviour, IPhaseable
{
    [SerializeField] private float m_WaitTime = 0.4f;
    private TilemapCollider2D m_Collider;
    private Coroutine m_CPhased;

    private void Awake()
    {
        m_Collider = GetComponent<TilemapCollider2D>();
    }

    public void RemoveCollision(GameObject interactor)
    {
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
