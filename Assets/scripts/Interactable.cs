using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    //add or remove interaction event to game event
    public bool useEvents;
    [SerializeField]
    public string promptMessage; //intractable ekt lagt gihm massage ek pnnn

    public virtual string OnLook()
    { return promptMessage; }

    public void BaseInteract()
    {
        if (useEvents)
            GetComponent<InteractionEvent>().Oninteract.Invoke();
        Interact();
    }
   protected virtual void Interact()
    {

    }
}
