using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class MovingLine : MonoBehaviour, IInteractable
{
    public string InteractMessage => objectInteractMessage;
    public string InteractionTag => "";

    [SerializeField]
    string objectInteractMessage;

    public bool Moving = false;

    public Transform MovementGroup;

    public float Speed = 5f, AdditionallSpeed;

    public UnityEvent SpeedEvent;

    public int CurrentLevel = 0, MaxLevel = 5;

    public void Interact()
    {
        AddSpeed();
    } 

    // Update is called once per frame
    void Update()
    {
        if(Moving)
        {
            MovementGroup.transform.position += new Vector3(0,0, -Speed * Time.deltaTime);
        }
    }

    public void AddSpeed()
    {
        if (CurrentLevel >= MaxLevel)
        {
            return; 
        }
        CurrentLevel += 1;
        if (!Moving)
        {
            Moving = true;
        }
        Speed *= AdditionallSpeed;
        SpeedEvent?.Invoke();
    }


}
