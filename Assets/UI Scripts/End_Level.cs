using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

public class End_Level : MonoBehaviour
{
    public GameObject panel;
    public GameObject player;
    public GameObject playerCamera;
    public PauseMenu PauseMenu;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    private void OnTriggerEnter(Collider other)
    {
        panel.SetActive(true);
        player.GetComponent<Player_Movement>().enabled = false;
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
        playerCamera.GetComponent<Cinemachine.CinemachineBrain>().enabled = false;
        PauseMenu.activeScreen = true;
    }
}
