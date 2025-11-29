using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightControl : MonoBehaviour
{
    public GameObject player;
    public Material skybox;
    public Camera main;
    public Light levelLight; // Reference to the light in your level
    public Color lightColor = Color.white; // Color of the light when activated
    public float lightTimer;

    private void Start()
    {
      Invoke("LightsOff", 3);
    }
    void LightsOff() 
    {
        levelLight.color = Color.black;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == player) // 
        {
            
            ToggleLight(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject == player) // 
        {
            ToggleLight(false);
        }
    }

    private void ToggleLight(bool state)
    {
        if (state)
        {
            levelLight.color = lightColor;
         //   RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Skybox;
         //   RenderSettings.skybox = skybox;

            // You can add more effects here, like intensity change or animation
        }
        else
        {
            // You can revert the light to its original state here
            levelLight.color = Color.black; // Example: Set light color to black when the button is off
          //  RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
          //  RenderSettings.skybox = null;
          //  RenderSettings.ambientLight = Color.black;
        }
    }
}
