using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Lightswitch : MonoBehaviour, IInteractable
{
    private GameObject m_LightObject;
    [SerializeField] private GameObject m_Bulb;

    private void Awake()
    {
        m_LightObject = GetComponentInChildren<Light2D>().gameObject;
        m_LightObject.SetActive(false);
    }

    public void Interact(GameObject interactor)
    {
        m_LightObject.SetActive(!m_LightObject.activeSelf);

        m_Bulb.GetComponent<SpriteRenderer>().color = m_LightObject.activeSelf ? Color.orange : Color.gray3;
    }
}
