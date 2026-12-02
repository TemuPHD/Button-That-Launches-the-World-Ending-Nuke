using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class autoclicknotif : MonoBehaviour
{
    private float adx = 0;
    private bool lock5 = false;
    public static bool Texttime5 = false;
    // Start is called before the first frame update
    void Start()
    {
        gameObject.transform.position = new Vector3(-30.71f,-2.06f,gameObject.transform.position.z);
    }

    // Update is called once per frame
    void Update()
    {
        adx = gameObject.transform.position.x;
        if(heatmaker.Heat == 0.5f)
        {
            if(A1.Autoclick == true)
            {
                gameObject.transform.position = new Vector3(gameObject.transform.position.x-0.5f,-2.06f,gameObject.transform.position.z);
            }
            else{
            if(adx >= -11.34f)
            {
                if(lock5 == false)
                {
                Texttime5 = true;
                lock5 = true;
                }
            }
            else
           {
                gameObject.transform.position = new Vector3(gameObject.transform.position.x+0.5f,-2.06f,gameObject.transform.position.z);
            }
            }
        }
        else
        {
            gameObject.transform.position = new Vector3(-30.71f,-2.06f,gameObject.transform.position.z);
            Texttime5 = false;
            lock5 = false;
        }
    }
}
