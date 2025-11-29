using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fireball : MonoBehaviour
{
    public GameObject player;
    public GameObject playerObject;
    public Vector3 respawnpoint;
    public float speed;
    public GameObject boxBounds;
    // Start is called before the first frame update
    void Update()
    {        
        transform.Translate(Vector3.right * speed * Time.deltaTime);
        //gameObject.transform.position += new Vector3(Time.deltaTime * speed, 0, 0);
        if (!boxBounds.GetComponent<BoxCollider>().bounds.Contains(transform.position))
        {
            Destroy(gameObject);
        }
    }

    // Update is called once per frame
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == playerObject)
        {
            player.transform.position = respawnpoint;
        }
    }
}