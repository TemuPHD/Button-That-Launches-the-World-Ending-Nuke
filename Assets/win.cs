using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class win : MonoBehaviour
{
    private bool playlock = false;
    AudioSource myAudioSource;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(lookbeforewin.truewin == true)
        {
            if(playlock == false){
            myAudioSource = GetComponent<AudioSource>();
            myAudioSource.Play();
            playlock = true;
            }
        }
        else
        {
            myAudioSource = GetComponent<AudioSource>();
            myAudioSource.Stop(); 
            playlock = false;
        }
    }
}
