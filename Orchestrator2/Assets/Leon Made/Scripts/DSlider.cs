using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DSlider : MonoBehaviour
{

    public Transform knob, minPoint, maxPoint;

    public float value01;

    public AudioSource TargetAudio;

    // Update is called once per frame
    void Update()
    {
        //knob.position = new Vector3(Mathf.Lerp(minPoint.position.x, maxPoint.position.x, value01), knob.position.y, knob.position.z);
        value01 = 1f / ((maxPoint.position.x - minPoint.position.x) / (knob.position.x - minPoint.position.x));
        TargetAudio.volume = value01;
    }
}
