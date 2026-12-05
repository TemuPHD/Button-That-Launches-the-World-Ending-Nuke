using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class simonsaysp : MonoBehaviour
{
    private bool shrinknot = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }
void OnMouseOver() {
    gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-2.36f);
    if (Input.GetMouseButtonDown(0))
    {
        if(simonsaysy.choice1 == 4)
        {
            simonsaysy.simonsaysr2 = true;
        }
        else
        {
            Nukecodes.worldend = true;
        }
    }
}
private void OnMouseExit()
    {
        gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-2.72f);
    }

    // Update is called once per frame
    void Update()
    {
        if(heatmaker.Heat >= 5)
        {
            gameObject.transform.position = new Vector3(3.81f,-5.67f,gameObject.transform.position.z); 
        }
        else
        {
            gameObject.transform.position = new Vector3(-999f,gameObject.transform.position.y,gameObject.transform.position.z); 
        }
        if(simonsaysy.round1 == 4)
        {
            if(shrinknot == false){
            if(transform.localScale.x >= 1.397495)
            {
                shrinknot = true;
            }
            else
            transform.localScale += new Vector3(-0.01f,-0.01f,-0.01f);
            }
            if(transform.localScale.x <= 2.087419)
            {
                transform.localScale += new Vector3(0.01f,0.01f,0.01f);
                simonsaysy.choice1 = 1;
            }
        }
    }
}
