using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Respawn : MonoBehaviour
{
    public GameObject player;
    public GameObject stick;
    public bool bounceable = false;
    public GameObject playerObject;
    public Vector3 respawnpoint;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void OnTriggerEnter(Collider other)
    {
        GameObject otherObj = other.gameObject;
        if (otherObj == playerObject && (otherObj.transform.parent.GetComponent<Player_Movement>().hasStick == true || stick == null || !bounceable)){
            player.GetComponent<Rigidbody>().velocity = new Vector3(0, 0, 0);
            player.transform.position = respawnpoint;
        }else if (otherObj == playerObject && otherObj.transform.parent.GetComponent<Player_Movement>().hasStick == false){
            otherObj.transform.parent.GetComponent<Player_Movement>().Bounce();
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (other.gameObject == playerObject && other.gameObject.transform.parent.GetComponent<Player_Movement>().hasStick == true){
            player.GetComponent<Rigidbody>().velocity = new Vector3(0, 0, 0);
            player.transform.position = respawnpoint;
        }
    }
}
