using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    public bool activeScreen;
    public GameObject panel;
    public GameObject player;
    public GameObject playerCamera;
    // Start is called before the first frame update
    void Start()
    {
    
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !activeScreen)
        {
            panel.SetActive(true);
            player.GetComponent<Player_Movement>().enabled = false;
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.Confined;
            playerCamera.GetComponent<Cinemachine.CinemachineBrain>().enabled = false;
            activeScreen = true;
        }
    }
}
