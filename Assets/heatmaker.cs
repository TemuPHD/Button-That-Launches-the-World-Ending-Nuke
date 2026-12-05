using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class heatmaker : MonoBehaviour
{
    private float Flamesrising = 0;
    public static float Heat = 0;
    public static float quipheat = 0;
    public static bool quipneed = true;
    // Start is called before the first frame update
    void Start()
    {
        gameObject.transform.position = new Vector3(-109.7f,0,-26.3f);
    }

    // Update is called once per frame
    void Update()
    {
        Flamesrising = gameObject.transform.position.y;
        if(Nukecodes.worldend == false)
        {
            gameObject.transform.position = new Vector3(-109.7f,gameObject.transform.position.y-0.05f,-26.3f);
        }
        if(Flamesrising < -4)
        {
            if (Flamesrising < -30.49982)
            {
                if(Flamesrising < -35)
                {
                    if(Flamesrising <= -107.1019)
                    {
                        if(Flamesrising <= -112)
                        {
                            if(Flamesrising <= -185.3086)
                            {
                                if(Flamesrising <= -256.011)
                                {
                                    if(Flamesrising <= -294.0517)
                                    {
                                        heatmaker.Heat = 5f;
                                    }
                                    else
                                    heatmaker.Heat = 4f;
                                }
                                else
                                heatmaker.Heat = 3f;
                            }
                            else
                            heatmaker.Heat = 2.1f;
                        }
                        else
                            heatmaker.Heat = 2f;
                    }
                    else
                   heatmaker.Heat = 1.1f; 
                }
                else
                heatmaker.Heat = 1;
            }
            else{
            if(Flamesrising < -19)
            heatmaker.quipheat = 0.5f;
            else
            heatmaker.Heat = 0.5f;
            }
        }
        else
        {
          heatmaker.Heat = 0;  
        }
        if(heatmaker.quipneed == false)
        {
            gameObject.transform.position = new Vector3(-109.7f,0,-26.3f);
            heatmaker.quipneed = true;
        }
    }
}
