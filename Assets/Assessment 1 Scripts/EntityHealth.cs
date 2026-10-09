using Unity.VisualScripting;
using UnityEngine;

public class EntityHealth : MonoBehaviour
{
    [SerializeField] private int m_CurrentHealth;
    [SerializeField] private int m_MaxHealth;

    //[SerializeField] private Vector3 m_RespawnLocation;
    public static Vector3 m_RespawnLocation = Vector3.zero;

    public void Damage()
    {
        
    }

    public void Death()
    {

    }

    public void Respawn()
    {

    }
}
