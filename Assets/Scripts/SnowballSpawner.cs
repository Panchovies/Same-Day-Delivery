using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SnowballSpawner : MonoBehaviour
{
    public GameObject snowball;
    public Transform parent;
    public GameObject player;
    public GameObject playerObject;
    float timer;
    // Start is called before the first frame update
    void Start()
    {
        timer = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if(timer >= 4){
            timer = 0;
            GameObject snowball1 = Instantiate(snowball, new Vector3(32.5f, 75.7f, 223.5f), Quaternion.identity, parent);
            GameObject snowball2 = Instantiate(snowball, new Vector3(32.5f, 75.7f, 208.5f), Quaternion.identity, parent);
            snowball1.GetComponent<Respawn>().player = player;
            snowball1.GetComponent<Respawn>().playerObject = playerObject;
            snowball2.GetComponent<Respawn>().player = player;
            snowball2.GetComponent<Respawn>().playerObject = playerObject;
        }
        timer += Time.deltaTime;
    }
}
