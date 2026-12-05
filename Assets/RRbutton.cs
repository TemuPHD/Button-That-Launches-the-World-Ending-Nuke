using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
public class RRbutton : MonoBehaviour
{
    public static bool openuprr = false;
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
            RRbutton.openuprr = true;
        }
}
void OnMouseExit()
    {
       gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-1.244891f);
    }
    // Update is called once per frame
    void Update()
    {
        if(heatmaker.Heat >= 2.1f)
        {
            gameObject.transform.position = new Vector3(Wallgobrr1rr.brickslide-3,gameObject.transform.position.y,gameObject.transform.position.z);
            if(Wallgobrr1rr.burronchange == true)
            {
                buttonwhere = Random.Range(1,7);
                RRbutton.openuprr = false;
            }
            if(buttonwhere == 1)
            {
                gameObject.transform.position = new Vector3(gameObject.transform.position.x,-2.54378f,gameObject.transform.position.z);
            }
            if(buttonwhere == 2)
            {
                gameObject.transform.position = new Vector3(gameObject.transform.position.x,-1.31378f,gameObject.transform.position.z);
            }
            if(buttonwhere == 3)
            {
                gameObject.transform.position = new Vector3(gameObject.transform.position.x,-0.0737799f,gameObject.transform.position.z);
            }
            if(buttonwhere == 4)
            {
                gameObject.transform.position = new Vector3(gameObject.transform.position.x,1.14622f,gameObject.transform.position.z);
            }
            if(buttonwhere == 5)
            {
                gameObject.transform.position = new Vector3(gameObject.transform.position.x,2.39622f,gameObject.transform.position.z);
            }
            if(buttonwhere == 6)
            {
                gameObject.transform.position = new Vector3(gameObject.transform.position.x,3.63622f,gameObject.transform.position.z);
            }
        }
        else
        {
            gameObject.transform.position = new Vector3(-99,gameObject.transform.position.y,-1.244891f);
        }
    }
}
