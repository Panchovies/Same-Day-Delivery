using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Music : MonoBehaviour
{
    public static bool musicOn = true;
    public Toggle toggle;
    // Start is called before the first frame update
    void Start()
    {
        toggle = gameObject.GetComponent<Toggle>();
        toggle.isOn = musicOn;
    }
    public void Invert()
    {
        musicOn = toggle.isOn;
    }
}
