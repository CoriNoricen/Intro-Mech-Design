using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MenuManager : Manager
{
    private UIDocument m_UIDocument;
    private Button m_Play, m_Exit;
    private FadeManager m_FadeManager;

    private bool m_Clicked = false;

    [SerializeField] string[] m_AddedScenesButtonOne;
    [SerializeField] string[] m_RemovedScenesButtonOne;
    [SerializeField] string[] m_AddedScenesButtonTwo;
    [SerializeField] string[] m_RemovedScenesButtonTwo;

    private void Awake()
    {
        m_AudioSource = GetComponent<AudioSource>();
        m_FadeManager = GameObject.FindGameObjectWithTag("FadeManager").GetComponent<FadeManager>();
        m_UIDocument = GetComponent<UIDocument>();

        if (m_UIDocument == null)
            Debug.LogError("No UIDocument found!");

        m_Play = m_UIDocument.rootVisualElement.Q<Button>("Playbtn");
        m_Exit = m_UIDocument.rootVisualElement.Q<Button>("Exitbtn");
    }

    private void OnEnable()
    {
        m_Play.RegisterCallback<ClickEvent>(Handle_PlayGame);
        m_Play.RegisterCallback<MouseEnterEvent>(Handle_Hover);

        m_Exit.RegisterCallback<ClickEvent>(Handle_Exit);
        m_Exit.RegisterCallback<MouseEnterEvent>(Handle_Hover);
    }

    private void OnDisable()
    {
        m_Play.UnregisterCallback<ClickEvent>(Handle_PlayGame);
        m_Exit.UnregisterCallback<ClickEvent>(Handle_Exit);
    }

    private void Handle_Hover(MouseEnterEvent mouseEnterEvent)
    {
        m_AudioSource.PlayOneShot(m_AudioClips[1]);
    }

    private void Handle_PlayGame(ClickEvent clickEvent)
    {
        if (m_Clicked)
            return;
        m_Clicked = true;

        m_AudioSource.PlayOneShot(m_AudioClips[0]);
        if (m_AddedScenesButtonOne.Length == 0 && m_RemovedScenesButtonOne.Length == 0)
            StartCoroutine(InvokeQuitGame());
        else
            StartCoroutine(InvokeChangeScene(m_AddedScenesButtonOne, m_RemovedScenesButtonOne));

        StartCoroutine(m_FadeManager.Fade());
    }

    private void Handle_Exit(ClickEvent clickEvent)
    {
        if (m_Clicked)
            return;
        m_Clicked = true;

        m_AudioSource.PlayOneShot(m_AudioClips[0]);
        if (m_AddedScenesButtonTwo.Length == 0 && m_RemovedScenesButtonTwo.Length == 0)
            StartCoroutine(InvokeQuitGame());
        else
            StartCoroutine(InvokeChangeScene(m_AddedScenesButtonTwo, m_RemovedScenesButtonTwo));

        StartCoroutine(m_FadeManager.Fade());
    }
}
