using UnityEngine;
using UnityEngine.UIElements;

public class PlayerUI : MonoBehaviour
{
    [SerializeField] private Sprite[] m_Sprite = new Sprite[2];
    private Image[] m_Hearts = new Image[10];
    private HealthComponent m_HealthComponent;

    VisualElement m_HeartElement;
    private void Awake()
    {
        //container
        VisualElement rootElement = new VisualElement();
        rootElement.name = "Container";
        GetComponent<UIDocument>().rootVisualElement.Add(rootElement);

        //heart container
        m_HeartElement = new VisualElement
        {
            name = "Heart Container"
        };
        m_HeartElement.AddToClassList("heartimagecontainer");
        rootElement.Add(m_HeartElement);
    }

    private void OnDestroy()
    {
        m_HealthComponent.OnDamaged += Handle_ChangeHealth;
    }

    public void SetHeartsInUI(HealthComponent healthComponent)
    {
        m_HealthComponent = healthComponent;
        for (int i = 1; i <= healthComponent.GetMaxHealth(); i++)
        {
            m_Hearts[i - 1] = new Image
            {
                name = "Heart " + i
            };

            m_Hearts[i - 1].AddToClassList("heartimage");
            m_HeartElement.Add(m_Hearts[i - 1]);
        }

        foreach (Image image in m_Hearts)
        {
            image.sprite = m_Sprite[0];
        }

        m_HealthComponent.OnDamaged += Handle_ChangeHealth;
        m_HealthComponent.OnDead += Handle_NoHealth;
    }

    private void Handle_ChangeHealth(MonoBehaviour causer, float currentHealth, float maxHealth, float damage)
    { 
        for (int i = 0; i <= (int)maxHealth - 1; i++)
            if (i < currentHealth)
                m_Hearts[i].sprite = m_Sprite[0];
            else
                m_Hearts[i].sprite = m_Sprite[1];
    }
    private void Handle_NoHealth(MonoBehaviour causer)
    {
        foreach (Image heart in m_Hearts)
            heart.sprite = m_Sprite[1];
    }
}
