using UnityEngine;

[CreateAssetMenu(fileName = "InteractablesSO", menuName = "Scriptable Objects/Interactables")]
public class Interactables : Items, IInteractable
{
    public virtual void Interact(GameObject interactor)
    {
        Debug.Log("Interacted");
    }
}
