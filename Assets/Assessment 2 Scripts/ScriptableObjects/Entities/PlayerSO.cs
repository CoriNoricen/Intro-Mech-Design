using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerSO", menuName = "Scriptable Objects/PlayerSO")]
public class Player : JuiceSO
{
    public Camera m_Camera;
    public float m_StrengthModifier = 3;

    public IEnumerator ZoomCamera(float duration, float cameraZoom)
    {
        if (m_Camera != null)
        {
            float t = 0;
            while (t < duration)
            {
                t += Time.deltaTime * m_StrengthModifier;
                yield return new WaitForFixedUpdate();
                m_Camera.orthographicSize = Mathf.Lerp(m_Camera.orthographicSize, cameraZoom, t / duration);
            }
        }
    }
}
