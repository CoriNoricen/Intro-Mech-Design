using UnityEngine;
using UnityEngine.UIElements;

public class FadeManager : MonoBehaviour
{
    private UIDocument m_UIDocument;
    private VisualElement m_VisualElement;

    private void Awake()
    {
        m_UIDocument = GetComponent<UIDocument>();

        if (m_UIDocument == null)
            Debug.LogError("No UIDocument found!");

        m_VisualElement = m_UIDocument.rootVisualElement;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Fade();
        //Unfade();
    }

    public void Unfade()
    {
        m_VisualElement.AddToClassList("UnFade");
        //m_VisualElement.RemoveFromClassList("Fade");
    }

    public void Fade()
    {
        m_VisualElement.AddToClassList("Fade");
        //m_VisualElement.RemoveFromClassList("UnFade");
    }
}
