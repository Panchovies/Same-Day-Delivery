using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewMoveWithPlatform : MonoBehaviour
{
    // User controlled player (cube)
    public GameObject PlayerObject;
    public GameObject Player;
    Vector3 startPos;
    public float magnitude;
    public float speed;
    public bool x;
    public bool y;
    public bool z;
    private void OnTriggerEnter(Collider other)
    {
        // The object that the platform is colliding with is the player.
        if (other.gameObject == PlayerObject)
        {
            // Parent of the players transform now becomes this platforms transform.
            // Player should now move with the platform.
            Player.transform.parent = transform;
        }
    }

    private void OnTriggerExit(Collider other)
    {

        if (other.gameObject == PlayerObject)
        {
            // Removes the platform's transform as the parent of the player's.
            Player.transform.parent = null;
        }
    }
    // Start is called before the first frame update
    


    void Start()
    {
        startPos = gameObject.transform.position;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector3 pos = gameObject.transform.position;
        if (x)
        {
            pos.x = startPos.x + magnitude * (Mathf.Sin(speed * Time.time) + 1);
        }
        if (y)
        {
            pos.y = startPos.y + magnitude * (Mathf.Sin(speed * Time.time) + 1);
        }
        if (z)
        {
            pos.z = startPos.z + magnitude * (Mathf.Sin(speed * Time.time) + 1);
        }
        gameObject.transform.position = pos;
    }
}
