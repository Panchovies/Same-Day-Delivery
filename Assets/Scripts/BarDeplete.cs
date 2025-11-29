using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class BarDeplete : MonoBehaviour
{
    public Image fillImage; // Reference to the UI Image with the fill
    public float changeRate = 0.1f; // Rate at which the fill changes
    private bool isPlayerInTrigger = false; // Track whether the player is in the trigger
    public GameObject player; // Player GameObject reference
    private Player_Movement playerStatus; // Reference to the PlayerStatus script
    public Vector3 respawnpoint;

    private void Start()
    {
        // Get the Player_Movement component from the player GameObject
        if (player != null)
        {
            playerStatus = player.GetComponent<Player_Movement>();
            if (playerStatus == null)
            {
                Debug.LogError("Player_Movement component not found on player object!");
            }
        }
        else
        {
            Debug.LogError("Player object not assigned!");
        }
    }

    private void Update()
    {
        // Increase or decrease fill amount based on player's presence in the trigger
        if (isPlayerInTrigger)
        {
            DecreaseFillAmount();
            if(fillImage.fillAmount <= 0){
                player.transform.position = respawnpoint;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInTrigger = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInTrigger = false;
        }
    }

    private void DecreaseFillAmount()
    {
        if (fillImage.fillAmount > 0)
        {
            fillImage.fillAmount -= changeRate * Time.deltaTime;
        }
    }
}
