using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Heatlevel3check : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(heatmaker.Heat >= 3f)
        {
            gameObject.transform.position = new Vector3(182,-0.86f,14.02f);
        }
        else
        {
            gameObject.transform.position = new Vector3(178.62f,-0.86f,-914.02f);
        }
    }
}
