using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookAtCamera : MonoBehaviour
{ 
    private enum CameraMode
    {
        LookAtCamera ,
        InvertLookAtCamera,
        LookStraight,
        InvertLookStraight
    }
    [SerializeField] CameraMode mode;
    private void LateUpdate()
    {
        switch (mode)
        {
            case CameraMode.LookAtCamera :
                transform.LookAt(Camera.main.transform.position);
                break;
            case CameraMode.InvertLookAtCamera : 
                Vector3 cameraDir = transform.position - Camera.main.transform.position;  
                transform.LookAt(transform.position + cameraDir);
                break;
            case CameraMode.LookStraight:
                transform.forward = Camera.main.transform.forward;
                break;
            case CameraMode.InvertLookStraight:
                transform.forward = -Camera.main.transform.forward;
                break;
        }
    }
}
