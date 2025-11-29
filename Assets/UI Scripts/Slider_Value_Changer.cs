using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Slider_Value_Changer : MonoBehaviour
{
    public GameObject text;
    public Slider slider;
    // Start is called before the first frame update
    void Start()
    {
        slider = gameObject.GetComponent<Slider>();
    }

    // Update is called once per frame
    public void UpdateText()
    {
        text.GetComponent<TMPro.TextMeshProUGUI>().text = FieldOfView.FOV.ToString();
    }
}
