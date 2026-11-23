using System.Collections;
using System.Collections.Generic;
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

        m_VisualElement = m_UIDocument.rootVisualElement.Q<VisualElement>("Background");
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(Unfade());
    }

    private IEnumerator Unfade()
    {
        m_VisualElement.pickingMode = PickingMode.Position;

        float t = 0;
        while (t < 3)
        {
            yield return null;
            t += Time.deltaTime;

            m_VisualElement.style.backgroundColor = new Color(0, 0, 0, 1 - (t / 3));
        }

        m_VisualElement.pickingMode = PickingMode.Ignore;
    }

    public IEnumerator Fade()
    {
        m_VisualElement.pickingMode = PickingMode.Position;

        float t = 0;
        while (t < 3)
        {
            yield return null;
            t += Time.deltaTime;

            m_VisualElement.style.backgroundColor = new Color(0, 0, 0, t / 3);
        }

        m_VisualElement.pickingMode = PickingMode.Ignore;
    }
}
