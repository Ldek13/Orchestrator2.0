using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IInteractable
{
    public string InteractMessage { get; }

    public string InteractionTag { get;  }
    public void Interact();
}
