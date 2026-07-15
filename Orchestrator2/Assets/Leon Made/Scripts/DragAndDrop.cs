using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DragAndDrop : MonoBehaviour
{

    Vector3 mousePosition;

    Rigidbody rb;

    //private float ForceWhenLeft = 1;

    public bool UsesLocalSpace = false;
    public bool LimitedX, LimitedY, LimitedZ;
    public float XLimit, YLimit, ZLimit;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private Vector3 GetMousePos()
    {
        if (UsesLocalSpace)
        {
            return Camera.main.WorldToScreenPoint(transform.localPosition);
        }
        else
        {
            return Camera.main.WorldToScreenPoint(transform.position);
        }
    }
    
    private void OnMouseDown()
    {
        mousePosition = Input.mousePosition - GetMousePos();
    }

    private void OnMouseUp()
    {
        //rb.AddForce(Vector3.MoveTowards(Camera.main.transform.position, transform.position, 1) * ForceWhenLeft);
    }

    private void OnMouseDrag()
    {
        Vector3 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition - mousePosition);
        if(LimitedX)
        {
            if (pos.x > XLimit)
            {
                pos.x = XLimit;
            }
            else if(pos.x < -XLimit)
            {
                pos.x = -XLimit;
            }
        }
        if (LimitedY)
        {
            if (pos.y > YLimit)
            {
                pos.y = YLimit;
            }
            else if (pos.y < -YLimit)
            {
                pos.y = -YLimit;
            }
        }
        if (LimitedZ)
        {
            if (pos.z > ZLimit)
            {
                pos.z = ZLimit;
            }
            else if (pos.z < -ZLimit)
            {
                pos.z = -ZLimit;
            }
        }

        if(UsesLocalSpace)
        {
            transform.localPosition = pos;
        }
        else
        {
            transform.position = pos;
        }

    }

}
