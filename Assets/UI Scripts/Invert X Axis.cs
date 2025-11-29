using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InvertXAxis : MonoBehaviour
{
    public static bool XAxisInverted = false;
    public Toggle toggle;
    // Start is called before the first frame update
    void Start()
    {
        toggle = gameObject.GetComponent<Toggle>();
        toggle.isOn = XAxisInverted;
    }
    public void Invert()
    {
        XAxisInverted = toggle.isOn;
    }
}
