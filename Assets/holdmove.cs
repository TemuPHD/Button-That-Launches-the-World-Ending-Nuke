using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class holdmove : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       if(heatmaker.Heat == 4)
        {
            if(Nukecodes.goleft == true)
            {
                gameObject.transform.position = new Vector3(gameObject.transform.position.x-0.01f,gameObject.transform.position.y,gameObject.transform.position.z);
            }
            else
            gameObject.transform.position = new Vector3(gameObject.transform.position.x+0.01f,gameObject.transform.position.y,gameObject.transform.position.z);
        }
        else
        {
            gameObject.transform.position = new Vector3(0.25f,-1.431696f,gameObject.transform.position.z);
        } 
    }
}
