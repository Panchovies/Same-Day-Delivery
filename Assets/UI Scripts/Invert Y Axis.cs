using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InvertYAxis : MonoBehaviour
{
    public static bool YAxisInverted = false;
    public Toggle toggle;
    // Start is called before the first frame update
    void Start()
    {
        toggle = gameObject.GetComponent<Toggle>();
        toggle.isOn = YAxisInverted;
    }
    public void Invert()
    {
        YAxisInverted = toggle.isOn;
    }
}
