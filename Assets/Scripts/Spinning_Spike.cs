using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spinning_Spike : MonoBehaviour
{
    Vector3 startPos;
    public Vector3 rotationRate;
    public float magnitude;
    public float movementSpeed;
    public float delay;
    // Start is called before the first frame update
    void Start()
    {
        startPos = gameObject.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 pos = gameObject.transform.position;
        Quaternion rot = gameObject.transform.rotation;
        gameObject.transform.localRotation *= Quaternion.Euler(rotationRate * (Mathf.Cos(movementSpeed * (Time.time + delay))));
        pos.y = startPos.y + magnitude * (Mathf.Sin(movementSpeed * (Time.time + delay)) + 1);
        gameObject.transform.position = pos;
    }
}
