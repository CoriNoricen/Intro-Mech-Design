using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemSO", menuName = "Scriptable Objects/ItemSO")]
public class Items : JuiceSO
{
    public string m_ItemName;

    private static int m_IDTracker;
    private int m_ID;

    private void Awake()
    {
        SetID();
    }

    public void SetID()
    {
        m_ID = m_IDTracker;
        m_IDTracker++;
    }
}
