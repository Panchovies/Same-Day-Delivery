using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class IncreaseBar : MonoBehaviour
{
    public Image fillImage;
    public float changeRate = 0.1f;
    public GameObject player;
    private bool isPlayerInTrigger = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (isPlayerInTrigger)
        {
            IncreaseFillAmount();
        }
        
    }

    private void IncreaseFillAmount()
    {
        if (fillImage.fillAmount < 1)
        {
            fillImage.fillAmount += changeRate * Time.deltaTime;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInTrigger = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInTrigger = false;
        }
    }
}
