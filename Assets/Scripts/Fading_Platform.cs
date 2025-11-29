using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fading_Platform : MonoBehaviour
{
    private MeshRenderer objRenderer;
    public GameObject childObject;
    public GameObject playerObject;
    public Player_Movement player;
    private bool isRoutineRunning = false;
    private bool inTrigger = false;
    public int fadeOut;
    public int fadeIn;
    private Collider objectCollider;
    // Start is called before the first frame update
    void Start()
    {
        objectCollider = childObject.GetComponent<Collider>();
        objRenderer = childObject.GetComponent<MeshRenderer>();
    }



    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == playerObject)
        {
            inTrigger = true;
            if (!isRoutineRunning)
            {
                StartCoroutine(Dissapear());
            }
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject == playerObject)
        {
            inTrigger = false;
        }
    }

    IEnumerator Dissapear()
    {
        isRoutineRunning = true;
        yield return StartCoroutine(Fade(-fadeOut));
        if (inTrigger)
        {
            player.grounded = false;
            if (player.transform.parent != null)
            {
                player.transform.parent = null;
            }
        }
        objectCollider.enabled = false;
        yield return StartCoroutine(Fade(fadeIn));
        objectCollider.enabled = true;
        isRoutineRunning = false;
    }
    //Coroutine to animate the object fading in and out, depending on if negative or not.
    //Negative for fading out, positive for in
    IEnumerator Fade(int numberOfSeconds)
    {
        float timer = 0;
        Color color = objRenderer.material.color;
        float original_alpha = color.a;
        while(timer < Mathf.Abs(numberOfSeconds))
        {
            timer += Time.deltaTime;
            if(timer > Mathf.Abs(numberOfSeconds))
            {
                timer = Mathf.Abs(numberOfSeconds);
            }
            objRenderer.material.SetColor("_Color", new Color(color.r, color.g, color.b, (original_alpha + (timer / numberOfSeconds))));
            yield return null;
        }
    }
}
