using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Nukefall : MonoBehaviour
{
    public AudioSource audioSource;
    private float nuketoground = 0;
    public static bool NUKED = false;
    private bool boomplay = false;
    private bool canfinish = true;
    public static bool losescreen = false;
    // Start is called before the first frame update
    void Start()
    {
        gameObject.transform.position = new Vector3(61.65f,12.53f,5.72f);
    }
//-8.1 y
    // Update is called once per frame
    void Update()
    {
        nuketoground = gameObject.transform.position.y;
        if(Nukecodes.worldend == true)
        {
            if(nuketoground < -8.47)
            {
                if(canfinish == true){
                if(boomplay == false){
                audioSource = GetComponent<AudioSource>();
                audioSource.Play();
                boomplay = true;
                }
                
                if(Nukefall.NUKED == false){
                StartCoroutine(WaitForFunction(1.5f));
                Nukefall.NUKED = true;
                }
                }
            }
            else
            gameObject.transform.position = new Vector3(61.65f,gameObject.transform.position.y-0.5f,5.72f);
        }
        else
        {
            Nukefall.NUKED = false;
            gameObject.transform.position = new Vector3(61.65f,12.53f,5.72f);
            canfinish = true;
            boomplay = false;
            gameObject.transform.position = new Vector3(61.65f,12.53f,5.72f);
        }
    }
    IEnumerator WaitForFunction(float wait)
{
    yield return new WaitForSeconds(wait);
    canfinish = false;
    Nukefall.losescreen = true;
    
    nuketoground = gameObject.transform.position.y;
}
}
