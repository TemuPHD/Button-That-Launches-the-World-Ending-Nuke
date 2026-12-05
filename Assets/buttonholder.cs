using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class buttonholder : MonoBehaviour
{
    AudioSource myAudioSource;
    public static bool audiolock = false;
    // Start is called before the first frame update
    void Start()
    {
        myAudioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if(heatmaker.Heat >= 4)
        {
            if(heatmaker.Heat == 5)
            {
                gameObject.transform.position = new Vector3(0.25f,-1.431696f,-0.75f);
            }
            else
            {
                if(Nukecodes.goleft == true)
            {
                gameObject.transform.position = new Vector3(gameObject.transform.position.x-0.01f,gameObject.transform.position.y,gameObject.transform.position.z);
            }
            else
            gameObject.transform.position = new Vector3(gameObject.transform.position.x+0.01f,gameObject.transform.position.y,gameObject.transform.position.z);
            }
        }
        else
        {
            gameObject.transform.position = new Vector3(0.25f,-1.431696f,-0.75f);
        }
        if(Nukecodes.worldend == true)
        {
            myAudioSource = GetComponent<AudioSource>();
            myAudioSource.Stop();
        }
        if(audiolock == false)
        {
            myAudioSource = GetComponent<AudioSource>();
            myAudioSource.Play();
            audiolock = true;
        }
        if(lookbeforewin.truewin == true)
        {
           myAudioSource = GetComponent<AudioSource>();
            myAudioSource.Stop(); 
        }
    }
}
