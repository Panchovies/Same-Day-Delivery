using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StickMovement : MonoBehaviour
{
    float timer;
    // Start is called before the first frame update
    void Start()
    {
        timer = 0;
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        Vector3 axis = Quaternion.Euler(0, transform.parent.rotation.eulerAngles.y, 0) * new Vector3(0, 0, 1);
        transform.RotateAround(transform.parent.parent.position, axis, -360 * Time.deltaTime);

        if(timer >= 0.5f){
            Destroy(gameObject);
        }
    }

    public void OnTriggerEnter(Collider other)
    {
        GameObject otherObj = other.gameObject;
        if(otherObj.GetComponent<Respawn>() != null)
        {
            transform.parent.parent.GetComponent<Player_Movement>().Bounce();
        }
    }
}
