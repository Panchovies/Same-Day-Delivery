using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwitchPanel : MonoBehaviour
{
    public GameObject panelToDisable;
    public GameObject panelToEnable;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    public void EnablePanel()
    {
        panelToEnable.SetActive(true);
    }

    public void DisablePanel()
    {
        panelToDisable.SetActive(false);
    }
}
