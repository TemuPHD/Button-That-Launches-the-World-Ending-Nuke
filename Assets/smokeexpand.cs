using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class smokeexpand : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        transform.localScale = new Vector3(1,1,1);
    }

    // Update is called once per frame
    void Update()
    {
        if(Nukefall.NUKED == true)
        {
            transform.localScale = new Vector3(transform.localScale.x+0.5f,transform.localScale.y+0.5f,transform.localScale.z+0.5f);
        }
        else
        {
            transform.localScale = new Vector3(1,1,1);
        }
    }
}
