using UnityEngine;
using UnityEngine.UIElements;

public class SignUI : MonoBehaviour
{
    private UIDocument m_UIDocument;

    private void Awake()
    {
        m_UIDocument = GetComponent<UIDocument>();

        if (m_UIDocument == null)
            Debug.LogError("No UIDocument found!");
    }

    public void SetText(string text)
    {
        m_UIDocument.rootVisualElement.Q<Label>("Label").text = text;
    }

    public void SetTransparent(bool turnTransparent)
    {
        if (turnTransparent)
        {
            m_UIDocument.rootVisualElement.Q<VisualElement>("Container").RemoveFromClassList("visible");
            m_UIDocument.rootVisualElement.Q<VisualElement>("Container").AddToClassList("invisible");
        }
        else
        {
            m_UIDocument.rootVisualElement.Q<VisualElement>("Container").RemoveFromClassList("invisible");
            m_UIDocument.rootVisualElement.Q<VisualElement>("Container").AddToClassList("visible");
        }
    }
}
