using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GunTurret : MonoBehaviour, IInteractable
{

    public string InteractMessage => objectInteractMessage;

    public string InteractionTag => "";
    public string TargetTag = "";

    [SerializeField]
    string objectInteractMessage;

    public UnityEvent ChosenEvent, UnSelectedEvent;

    public bool Aiming = false;

    private PlayerMovement player;
    private MoveCamera moveCamera;

    private Camera MainCamera;

    public Transform playerSpot;

    private Transform OriginalPlayerSpot;

    [SerializeField]
    private float Range = 10, Area = 2.5f;

    IInteractable currentTarget;


    private void Start()
    {
        player = FindObjectOfType<PlayerMovement>();
        moveCamera = FindObjectOfType<MoveCamera>();
        MainCamera = moveCamera.GetComponentInChildren<Camera>();
    }

    public void Interact()
    {
        if (Aiming)
        {
            Exit();
        }
        else
        {
            Enter();
        }
    }

    private void Update()
    {
        if (Aiming)
        {
            transform.rotation = moveCamera.transform.rotation;
            player.transform.position = playerSpot.position;

            if (Input.GetKeyUp(KeyCode.E) || Input.GetKeyUp(KeyCode.Mouse0))
            {
                Exit();
            }


            Ray ray = MainCamera.ViewportPointToRay(new Vector2(Area, Area));
            
            Physics.Raycast(ray, out var hit, Range);

            Vector3 originOfTheRay = ray.origin;
            Vector3 directionOfTheRay = ray.direction;

            currentTarget = hit.collider?.GetComponent<IInteractable>();

            Debug.DrawRay(originOfTheRay, directionOfTheRay);
            if (currentTarget != null)
            {
                Debug.Log("HasTarget " + currentTarget.InteractionTag);
                if (currentTarget.InteractionTag == TargetTag)
                {
                    Debug.Log("Tag worked");
                    currentTarget.Interact();
                }
            }
        }
    }

    public void Enter()
    {
        UnSelectedEvent?.Invoke();
        Aiming = true;
        player.SetCanMove(false);
        player.transform.position = playerSpot.position;
        player.Visible(false);
        OriginalPlayerSpot = moveCamera.player;
        moveCamera.player = playerSpot;

        //player.transform.SetParent(playerSpot.transform);
    }

    public void Exit()
    {
        ChosenEvent?.Invoke();
        Aiming = false;
        player.SetCanMove(true);
        player.Visible(true);
        moveCamera.player = OriginalPlayerSpot;

        //player.transform.SetParent(null);
    }

}
