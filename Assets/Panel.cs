using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Panel : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(heatmaker.Heat >= 5)
        {
            gameObject.transform.position = new Vector3(0.25f,-5.68f,-1.85f); 
        }
        else
        {
            gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-99.75f); 
        }
    }
}
