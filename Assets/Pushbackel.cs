using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pushbackel : MonoBehaviour
{
    private bool holdprev = false;
    public static float appLoach = -70;
    // Start is called before the first frame update
    void Start()
    {
         gameObject.transform.position = new Vector3(-996.5f,0.4528618f,gameObject.transform.position.z);
    }
void OnMouseOver() {
    
    gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-1.1544891f);
    
    if (Input.GetMouseButtonDown(0))
    {
        if(holdprev == false)
            {
                if(appLoach >= -70)
                appLoach = appLoach-1;
                Pushbacker.appRoach = Pushbacker.appRoach+1;
                holdprev = true;
                Nukecodes.goleft = true;
            }
    }
        else
        {
            holdprev = false;
        }
}
private void OnMouseExit()
    {
        gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-1.244891f);
    }
    // Update is called once per frame
    void Update()
    {
        if(heatmaker.Heat >= 3)
        {
            if(heatmaker.Heat >= 4)
            {
                if(heatmaker.Heat >= 5)
                {
                    gameObject.transform.position = new Vector3(-996.5f,0.4528618f,gameObject.transform.position.z);
                }
                else{
                gameObject.transform.position = new Vector3(gameObject.transform.position.x-0.01f,0.4528618f,gameObject.transform.position.z);
            appLoach = appLoach+0.03f;
                }
            }
            else
            {
               gameObject.transform.position = new Vector3(-6.5f,0.4528618f,gameObject.transform.position.z);
            appLoach = appLoach+0.03f; 
            }
            
        }
        else
        {
            gameObject.transform.position = new Vector3(-996.5f,0.4528618f,gameObject.transform.position.z);
        }
        
    }
}
