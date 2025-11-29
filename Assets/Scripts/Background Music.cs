using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundMusic : MonoBehaviour
{
    AudioSource music;
    // Start is called before the first frame update
    void Start()
    {
        music = gameObject.GetComponent<AudioSource>();
        music.mute = !Music.musicOn;
    }

    // Update is called once per frame
    void Update()
    {
        music.mute = !Music.musicOn;
    }
}
