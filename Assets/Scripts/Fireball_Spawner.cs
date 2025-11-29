using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fireball_Spawner : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject fireball;
    public Vector3 rotationRate;
    public GameObject player;
    public GameObject playerObject;
    public GameObject bounds;
    public float spawnRate;
    public Transform spawn;
    public float speedOfFireball;
    float timer;
    void Start()
    {
        timer = 0;
    }

    // Update is called once per frame
    void Update()
    {
        transform.localRotation *= Quaternion.Euler(rotationRate * Time.deltaTime);
        if (timer >= spawnRate)
        {
            GameObject spawned = Instantiate(fireball, spawn.position, transform.rotation);
            spawned.GetComponent<Fireball>().player = player;
            spawned.GetComponent<Fireball>().playerObject = playerObject;
            spawned.GetComponent<Fireball>().speed = speedOfFireball;
            spawned.GetComponent<Fireball>().boxBounds = bounds;
            timer = 0;
        }
        timer += Time.deltaTime;
    }
}
