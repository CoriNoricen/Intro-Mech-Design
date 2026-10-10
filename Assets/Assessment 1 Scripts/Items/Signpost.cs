using System.Runtime.CompilerServices;
using UnityEngine;

public class Signpost : MonoBehaviour, IInteractable
{
    [SerializeField] private int m_SignNumber = 0;
    private string[] m_SignLines;

    private bool m_IsReading = false;

    private void Awake()
    {
        //find corresponding line
        m_SignLines = FindSignLines();
    }

    private string[] FindSignLines()
    {
        //read from file
        string[] s = { };
        return s;
    }

    public void Interact(GameObject interactor)
    {
        if (m_IsReading)
        {
            //sign text changes to next line
            //if lineNo and size are same (ish), end
        }
        else
        {
            //show first line
        }
    }
}
