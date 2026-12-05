using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
public class Lbutton : MonoBehaviour
{
    public static bool openupl = false;
    private float buttonwhere = 0;
    // Start is called before the first frame update
    void Start()
    {
        gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-1.244891f);
        buttonwhere = Random.Range(1,7);
    }
void OnMouseOver() {
    gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-0.944891f);
    if (Input.GetMouseButtonDown(0))
        {
            openupl = true;
        }
}
void OnMouseExit()
    {
       gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-1.244891f);
    }
    // Update is called once per frame
    void Update()
    {
        if(heatmaker.Heat >= 2)
        {
            gameObject.transform.position = new Vector3(Wallgobrr1l.brickslide+3,gameObject.transform.position.y,gameObject.transform.position.z);
            if(Wallgobrr1l.buttonchange == true)
            {
                buttonwhere = Random.Range(1,7);
                openupl = false;
            }
            if(buttonwhere == 1)
            {
                gameObject.transform.position = new Vector3(gameObject.transform.position.x,-2.54378f,gameObject.transform.position.z);
            }
            if(buttonwhere == 2)
            {
                gameObject.transform.position = new Vector3(gameObject.transform.position.x,-1.81378f,gameObject.transform.position.z);
            }
            if(buttonwhere == 3)
            {
                gameObject.transform.position = new Vector3(gameObject.transform.position.x,-0.5737799f,gameObject.transform.position.z);
            }
            if(buttonwhere == 4)
            {
                gameObject.transform.position = new Vector3(gameObject.transform.position.x,0.64622f,gameObject.transform.position.z);
            }
            if(buttonwhere == 5)
            {
                gameObject.transform.position = new Vector3(gameObject.transform.position.x,1.89622f,gameObject.transform.position.z);
            }
            if(buttonwhere == 6)
            {
                gameObject.transform.position = new Vector3(gameObject.transform.position.x,3.13622f,gameObject.transform.position.z);
            }
        }
        else
        {
            gameObject.transform.position = new Vector3(-99,gameObject.transform.position.y,-1.244891f);
        }
    }
}
