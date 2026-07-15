using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PlaneSwitch : MonoBehaviour, IInteractable
{

    //public Material BackgroundMaterial;
    public MeshRenderer mesh;

    public List<Material> SavedMaterials;

    public UnityEvent RollOut, RollIn;

    public float RollOutTime = 3.5f;

    [SerializeField]
    private int index = 0;

    public string InteractMessage => objectInteractMessage;
    public string InteractionTag => "";

    [SerializeField]
    string objectInteractMessage;

    public void ChangeBackgrounds()
    {
        index += 1;
        if(index >= SavedMaterials.Count)
        {
            index = 0;
        }
        RollIn?.Invoke();
        Invoke("RollOutBackground", RollOutTime);
    }

    public void RollOutBackground()
    {
        //BackgroundMaterial.SetTexture("_BaseMap", SavedTexture[index]);
        mesh.material = SavedMaterials[index];

        RollOut?.Invoke();
    }

    public void Interact()
    {
        ChangeBackgrounds();
    }
}
