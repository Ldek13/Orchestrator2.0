using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class InteractionController : MonoBehaviour
{
    [SerializeField]
    Camera playerCamera;

    [SerializeField]
    TextMeshProUGUI interactionText;

    [SerializeField]
    float interactionDistance = 5f;


    IInteractable currentTargetedInteractable;

    // Update is called once per frame
    void Update()
    {
        UpdateCurrentInteractable();

        UpdateInteractionText();

        CheckInteractionInput();
    }

    public void UpdateCurrentInteractable()
    {
        var ray = playerCamera.ViewportPointToRay(new Vector2(0.5f, 0.5f));
 
        Physics.Raycast(ray, out var hit, interactionDistance);

        currentTargetedInteractable = hit.collider?.GetComponent<IInteractable>();
    }

    void UpdateInteractionText()
    {
        if(currentTargetedInteractable == null)
        {
            interactionText.text = string.Empty;
            return; 
        }

        interactionText.text = currentTargetedInteractable.InteractMessage;
    }

    void CheckInteractionInput()
    {
        if((Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Mouse0)) && currentTargetedInteractable != null)
        {
            currentTargetedInteractable.Interact();
        }
    }
}
