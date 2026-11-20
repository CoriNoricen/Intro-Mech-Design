using UnityEngine;

public class SecretEnding : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SecretItem.OnAllCollected += RemoveCollision;
    }

    private void RemoveCollision()
    {
        GetComponent<BoxCollider2D>().enabled = false;
    }
}
