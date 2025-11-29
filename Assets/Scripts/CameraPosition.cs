using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraTracker : MonoBehaviour
{
    // Static variable to hold the camera's position
    public static Vector3 CameraPosition;

    void Update()
    {
        // Update the static variable with the camera's current position every frame
        CameraPosition = transform.position;
    }
}