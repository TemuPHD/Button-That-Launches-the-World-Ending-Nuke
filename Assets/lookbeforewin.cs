using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class lookbeforewin : MonoBehaviour
{
    private float Flamesrising = 0;
    public static bool truewin = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Flamesrising = gameObject.transform.position.y;
        if(cable.win == true)
        {
            gameObject.transform.position = new Vector3(-109.7f,gameObject.transform.position.y-0.05f,-26.3f);
        }
        else
        {
            gameObject.transform.position = new Vector3(-109.7f,0,-26.3f);
        }
        if(Flamesrising <= -1)
        {
            cable.win = false;
            lookbeforewin.truewin = true;
        }
    }
}
