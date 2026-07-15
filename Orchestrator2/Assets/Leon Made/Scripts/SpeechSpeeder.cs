using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class SpeechSpeeder : MonoBehaviour, IInteractable
{
    public string InteractMessage => objectInteractMessage;
    public string InteractionTag => "";

    [SerializeField]
    string objectInteractMessage;

    public List<AudioSource> SpeechSources;

    public float Speed = 5f, AdditionallSpeed;

    public UnityEvent SpeedEvent;

    public int CurrentLevel = 0, MaxLevel = 5;

    public void Interact()
    {
        AddSpeed();
    }
     

    public void AddSpeed()
    {
        if (CurrentLevel >= MaxLevel)
        {
            return;
        }
        CurrentLevel += 1;
 
        Speed += AdditionallSpeed;
        foreach(AudioSource thing in SpeechSources)
        {
            thing.pitch = Speed;
        }
        SpeedEvent?.Invoke();
    }

}
