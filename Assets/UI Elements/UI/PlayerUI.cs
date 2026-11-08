using UnityEngine;
using UnityEngine.UIElements;

public class PlayerUI : MonoBehaviour
{
    [SerializeField] private Sprite[] m_Sprite = new Sprite[2];
    private Image[] m_Hearts = new Image[10];

    private void Awake()
    {
        //container
        VisualElement rootElement = new VisualElement();
        rootElement.name = "Container";
        GetComponent<UIDocument>().rootVisualElement.Add(rootElement);

        //heart container
        VisualElement heartElement = new VisualElement
        {
            name = "Heart Container"
        };
        heartElement.AddToClassList("heartimagecontainer");
        rootElement.Add(heartElement);

        //hearts
        for (int i = 1; i <= 10; i++)
        {
            m_Hearts[i - 1] = new Image
            {
                name = "Heart " + i
            };

            m_Hearts[i - 1].AddToClassList("heartimage");
            heartElement.Add(m_Hearts[i - 1]);
        }
    }

    private void Start()
    {
        foreach (Image image in m_Hearts)
        {
            image.sprite = m_Sprite[0];
        }
    }
}
