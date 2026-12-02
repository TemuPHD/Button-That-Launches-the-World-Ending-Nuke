using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class kaboomexpand : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        transform.localScale = new Vector3(0.05f,0.05f,0.05f);
    }

    // Update is called once per frame
    void Update()
    {
        if(Nukefall.NUKED == true)
        transform.localScale = new Vector3(transform.localScale.x+0.4f,transform.localScale.y+0.4f,transform.localScale.z+0.4f);
        else
        transform.localScale = new Vector3(0.05f,0.05f,0.05f);
    }
}
