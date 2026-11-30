using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Nukefall : MonoBehaviour
{
    private float nuketoground = 0;
    public static bool NUKED = false;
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
            if(nuketoground == -8.47)
            {
                Nukefall.NUKED = true;
            }
            else
            gameObject.transform.position = new Vector3(61.65f,gameObject.transform.position.y-0.5f,5.72f);
        }
    }
}
