using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class visiontrack : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        gameObject.transform.position = new Vector3(0,1,-20);
    }

    // Update is called once per frame
    void Update()
    {
        if(lookbeforewin.truewin == true)
        {
            gameObject.transform.position = new Vector3(624.4f,-8,-20);
        }
        else{
        if(Nukecodes.worldend == true)
        {
            if(Nukefall.losescreen == true)
            {
                gameObject.transform.position = new Vector3(200.42f,1,-20);
            }
            else
            gameObject.transform.position = new Vector3(61.6f,1,-20);
        }
        else
        {
            gameObject.transform.position = new Vector3(0,1,-20);
        }
        }
    }
}
