using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Settings : MonoBehaviour
{
    //public 
    public static float FOV = 40;
    public static bool XAxisInverted = false;
    public static bool YAxisInverted = false;
    public Slider slider;
    public Toggle toggle;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void ChangeFOV()
    {
        FOV = slider.value;
    }

    public void InvertXAxis()
    {
        XAxisInverted = toggle.isOn;
    }

    public void InvertYAxis()
    {
        YAxisInverted = toggle.isOn;
    }
}
