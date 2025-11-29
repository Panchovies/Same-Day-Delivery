using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewPressurePlate : MonoBehaviour
{
    public GameObject objectToAffect;
    private NewMoveWithPlatform newMoveWithPlatformScript;
    private Vector3 originalPosition;
    public float displacement = 0.2f; // How much the plate moves down
    private bool isTriggered = false;  // Flag to track if the pressure plate has been triggered

    void Start()
    {
        originalPosition = transform.position;
        newMoveWithPlatformScript = objectToAffect.GetComponent<NewMoveWithPlatform>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isTriggered && other.CompareTag("Player")) // Check if not already triggered and if the collider is the player
        {
            // Move the plate down
            transform.position = new Vector3(originalPosition.x, originalPosition.y - displacement, originalPosition.z);
            if (newMoveWithPlatformScript != null)
            {
                newMoveWithPlatformScript.enabled = true;  // Enable the script
            }
            isTriggered = true; // Set the flag to true so it doesn't trigger again
            Debug.Log("Pressure Plate Activated!");
        }
    }
}