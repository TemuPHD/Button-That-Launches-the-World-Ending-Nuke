using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Heatlevel2check : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(heatmaker.Heat >= 2f)
        {
            gameObject.transform.position = new Vector3(180.29f,-0.86f,14.02f);
        }
        else
        {
            gameObject.transform.position = new Vector3(178.62f,-0.86f,-914.02f);
        }
    }
}
