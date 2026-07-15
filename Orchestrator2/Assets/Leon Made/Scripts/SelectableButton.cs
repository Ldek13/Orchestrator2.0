using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class SelectableButton : MonoBehaviour, IInteractable
{
    
    public string InteractMessage => objectInteractMessage;
    public string InteractionTag => Tag;

    public string Tag;

    [SerializeField]
    string objectInteractMessage;

    public UnityEvent ChosenEvent;

    public bool Usable = true, LosesUsabilityAfterUsage = false;

    public List<SelectableButton> OtherOptions;

    public void Interact()
    {
        if(Usable)
        {
            ChosenEvent?.Invoke();
            
            if(LosesUsabilityAfterUsage)
            {
                Usable = false;
            }

            foreach (SelectableButton thing in OtherOptions)
            {
                thing.Usable = false; 
            }
        }
    }

    public void ChangUsable(bool use)
    {
        Usable = use;
    }

}
