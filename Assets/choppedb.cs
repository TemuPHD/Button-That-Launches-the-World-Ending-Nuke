using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class choppedb : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(cable.win == true)
        {
            gameObject.transform.position = new Vector3(0.25f,-12.48f,gameObject.transform.position.z);
        }
        else
        {
            gameObject.transform.position = new Vector3(-999,-999,gameObject.transform.position.z);
        }
    }
}
