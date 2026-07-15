using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ClipSwitch : MonoBehaviour, IInteractable
{
    public string InteractMessage => objectInteractMessage;
    public string InteractionTag => "";

    [SerializeField]
    string objectInteractMessage;

    public AudioSource SpeechSource;

    public float Speed = 5f, AdditionallSpeed;

    public UnityEvent SpeedEvent;

    public int CurrentLevel = 0, MaxLevel = 5;

    public List<AudioClip> AudioClips;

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
        SpeechSource.clip = AudioClips[CurrentLevel];
        SpeedEvent?.Invoke();
    }

}
