using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SnowballMovement : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        transform.localScale = new Vector3(0, 0, 0);
    }

    // Update is called once per frame
    void Update()
    {
        if(transform.localScale.x < 12){
            transform.localScale += new Vector3(3, 3, 3) * Time.deltaTime;
        }

        if(transform.position.y > -0.3f){
            transform.position += new Vector3(-18.2f, -15, -7.7f) * Time.deltaTime;
        }else if(transform.position.x > -133){
            transform.position += new Vector3(-24.8f, 0, 0) * Time.deltaTime;
        }else if(transform.position.y > -20.3f){
            transform.position += new Vector3(-20, -10, 0) * Time.deltaTime;
        }else{
            Destroy(gameObject);
        }
    }
}
