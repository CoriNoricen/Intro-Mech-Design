using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MenuManager : Manager
{
    private UIDocument m_UIDocument;
    private Button m_Play, m_Exit;
    [SerializeField] string[] m_AddedScenes;
    [SerializeField] string[] m_RemovedScenes;

    private void Awake()
    {
        m_UIDocument = GetComponent<UIDocument>();

        if (m_UIDocument == null)
            Debug.LogError("No UIDocument found!");

        m_Play = m_UIDocument.rootVisualElement.Q<Button>("Playbtn");
        m_Exit = m_UIDocument.rootVisualElement.Q<Button>("Exitbtn");
    }

    private void OnEnable()
    {
        m_Play.RegisterCallback<ClickEvent>(Handle_PlayGame);
        m_Exit.RegisterCallback<ClickEvent>(Handle_Exit);
    }

    private void OnDisable()
    {
        m_Play.UnregisterCallback<ClickEvent>(Handle_PlayGame);
        m_Exit.UnregisterCallback<ClickEvent>(Handle_Exit);
    }

    private void Handle_PlayGame(ClickEvent clickEvent)
    {
        InvokeChangeScene(m_AddedScenes, m_RemovedScenes);
    }

    private void Handle_Exit(ClickEvent clickEvent)
    {
        InvokeChangeScene(m_AddedScenes, m_RemovedScenes);
    }
}
