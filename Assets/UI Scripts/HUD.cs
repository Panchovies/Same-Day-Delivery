using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HUD : MonoBehaviour
{
    public GameObject Tips;
    public PauseMenu PauseMenu;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Tips.SetActive(!PauseMenu.activeScreen);
    }
}
