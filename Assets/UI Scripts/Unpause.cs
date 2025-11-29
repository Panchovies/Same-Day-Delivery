using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Unpause : MonoBehaviour
{
    public GameObject panel;
    public GameObject player;
    public GameObject playerCamera;
    public PauseMenu PauseMenu;
    // Start is called before the first frame update
    void Start()
    {

    }

    public void DisablePanel()
    {
        panel.SetActive(false);
        player.GetComponent<Player_Movement>().enabled = true;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        playerCamera.GetComponent<Cinemachine.CinemachineBrain>().enabled = true;
        PauseMenu.activeScreen = false;
    }
}
