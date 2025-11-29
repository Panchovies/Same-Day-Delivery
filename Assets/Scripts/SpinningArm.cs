using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpinningArm : MonoBehaviour
{
    public float rotationSpeed = 100.0f;
    public float knockbackForce = 500.0f;
    public GameObject playerObj;
    public GameObject player;

    public bool x, y, z;

    // Update is called once per frame
    void FixedUpdate()
    {
        if (x)
            transform.Rotate(0, rotationSpeed * Time.deltaTime, 0);
        else if (y)
            transform.Rotate(rotationSpeed * Time.deltaTime, 0, 0);
        else
            transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject == playerObj) {
            Vector3 knockbackDir = (transform.position - other.contacts[0].point).normalized;
            player.GetComponent<Rigidbody>().AddForce(knockbackDir * knockbackForce);
        }
    }
}
