using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Lightswitch : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject m_Bulb;

    private void Awake()
    {
    
    }

    public void Interact(GameObject interactor)
    {
        m_Bulb.SetActive(true);
    }
}
