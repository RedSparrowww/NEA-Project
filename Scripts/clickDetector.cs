using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class clickDetector : MonoBehaviour
{
    // Variables to see if front or back of the car was clicked
    public bool isFront;
    public bool isBack;
    public void Update()
    {
        //Check if left click was clicked
        if (Input.GetMouseButtonDown(0)) // 0 = left click
        {
            // Creates ray from the camera to the mouse position (we need the ray to detect the 3D object in the 3D scene that the cursor is hovering over)
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            
            //Make ray to see if the object has been hit
            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider != null && hit.collider.CompareTag("front"))
                {
                    isFront = true;
                    
                    Debug.Log("Front clicked: " + hit.collider.gameObject.name);
                }
            }
            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider != null && hit.collider.CompareTag("back"))
                {
                    isBack = false;
                    Debug.Log("back clicked: " + hit.collider.gameObject.name);
                }
            }
        }
    }
}

