using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
public class Gate1rr : MonoBehaviour
{
    private float brickslide = 0;
    // Start is called before the first frame update
    void Start()
    {
        gameObject.transform.position = new Vector3(-34.09f,gameObject.transform.position.y,-99.75f);
    }
void OnMouseOver() {
    Mouse.current.WarpCursorPosition(new Vector2(Floor.MouseX-20f,Floor.MouseY));
}
void OnMouseExit()
    {
        if(Floor.MouseX <= brickslide-19.5f)
        {
            Mouse.current.WarpCursorPosition(new Vector2(brickslide-19.5f,Floor.MouseY));
        }
    }
    // Update is called once per frame
    void Update()
    {
        brickslide = gameObject.transform.position.x;
        if(heatmaker.Heat >= 2.1f)
        {
            if(RRbutton.openuprr == true)
            {
                gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-99.75f);
            }
            if(brickslide <= 0.17)
            {
               gameObject.transform.position = new Vector3(Wallgobrr1rr.brickslide-0.2f,gameObject.transform.position.y,gameObject.transform.position.z);
            }
            else
            {
                gameObject.transform.position = new Vector3(-34.09f,gameObject.transform.position.y,-99.75f);
            }
        }
        else
        {
            gameObject.transform.position = new Vector3(-34.09f,gameObject.transform.position.y,-99.75f);
        }
        if(Wallgobrr1rr.disablewar == 1)
        {
            if(RRbutton.openuprr == false)
            gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-0.75f);
        }
        else
        gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-99.75f);
        if(heatmaker.Heat >= 5)
        {
            brickslide = -999;
        }
    }
}
