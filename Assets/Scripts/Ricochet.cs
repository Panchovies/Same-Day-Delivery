using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ricochet : MonoBehaviour
{
    public float rotationSpeed = 100.0f;
    public float knockbackForce = 500.0f;
    public GameObject playerObj;
    public GameObject player;
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject == playerObj)
        {
            Vector3 knockbackDir = (transform.position - other.contacts[0].point).normalized;
            player.GetComponent<Rigidbody>().AddForce(knockbackDir * knockbackForce, ForceMode.Impulse);
        }
    }
}
