using RoamMoon.SimpleDissolve;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class DissolvingBox : MonoBehaviour, IInteractable
{
    [SerializeField] private SimpleDissolveEffect m_Dissolve;
    [SerializeField] private AudioClip m_SoundEffect;

    public void Interact(GameObject interactor)
    {
        Camera.main.GetComponent<AudioSource>().PlayOneShot(m_SoundEffect);
        m_Dissolve.enabled = true;
        StartCoroutine(DestroyBox());
    }

    private IEnumerator DestroyBox()
    {
        //check when box has finished dissolving
        while (m_Dissolve.playing == true)
        {
            yield return new WaitForFixedUpdate();
            if (m_Dissolve.playing == false)
                Destroy(gameObject);
        }
    }
}
