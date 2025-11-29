using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SFX : MonoBehaviour
{
    public static bool SFXOn = true;
    public Toggle toggle;
    // Start is called before the first frame update
    void Start()
    {
        toggle = gameObject.GetComponent<Toggle>();
        toggle.isOn = SFXOn;
    }
    public void Invert()
    {
        SFXOn = toggle.isOn;
    }
}
