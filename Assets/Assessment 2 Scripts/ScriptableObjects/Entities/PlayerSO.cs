using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerSO", menuName = "Scriptable Objects/PlayerSO")]
public class Player : JuiceSO
{
    public Camera m_Camera;
    public float m_CameraZoom = 3.5f;

    public IEnumerator ZoomCamera(float duration, float strengthModifier)
    {
        if (m_Camera != null)
        {
            float t = 0;
            while (t < duration)
            {
                t += Time.deltaTime * strengthModifier;
                yield return new WaitForFixedUpdate();
                m_Camera.orthographicSize = Mathf.Lerp(m_Camera.orthographicSize, m_CameraZoom, t / duration);
            }
        }
    }
}
