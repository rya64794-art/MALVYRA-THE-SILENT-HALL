
using UnityEngine;

public abstract class InteractableObject : MonoBehaviour
{
    [HideInInspector]
    public string interactionFeedback = "";

    public virtual string GetInteractionPrompt()
    {
        return "PRESS E TO INTERACT";
    }

    public abstract void Interact();
}
