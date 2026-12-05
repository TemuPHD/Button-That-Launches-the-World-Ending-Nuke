using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
public class Wallgobrr1l : MonoBehaviour
{
    public static float brickslide = 0;
    public static int disablewall = 0;
    public static bool buttonchange = false;
    // Start is called before the first frame update
    void Start()
    {
     gameObject.transform.position = new Vector3(-34.09f,gameObject.transform.position.y,-0.75f);
     Wallgobrr1l.disablewall = Random.Range(1,7);
    }
void OnMouseOver() {
    Mouse.current.WarpCursorPosition(new Vector2(Floor.MouseX+20f,Floor.MouseY));
}
void OnMouseExit()
    {
        if(Floor.MouseX <= Wallgobrr1l.brickslide-19.5f)
        {
            Mouse.current.WarpCursorPosition(new Vector2(brickslide-19.5f,Floor.MouseY));
        }
    }
    // Update is called once per frame
    void Update()
    {
        Wallgobrr1l.brickslide = gameObject.transform.position.x;
        if(heatmaker.Heat >= 1)
        {
            if(Wallgobrr1l.brickslide <= 0.17)
            {
               gameObject.transform.position = new Vector3(brickslide+0.2f,gameObject.transform.position.y,-0.75f);
               Wallgobrr1l.buttonchange = false;
            }
            else
            {
                gameObject.transform.position = new Vector3(-34.09f,gameObject.transform.position.y,-0.75f);
                Wallgobrr1l.disablewall = Random.Range(1,7); 
                Wallgobrr1l.buttonchange = true;
            }
        }
        else
        {
            gameObject.transform.position = new Vector3(-34.09f,gameObject.transform.position.y,-0.75f);
        }
        if(Wallgobrr1l.disablewall == 1)
        {
               gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-99.75f); 
        }
        else
        gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-0.75f);
        if(heatmaker.Heat >= 5)
        {
            brickslide = -999;
        }
        if(heatmaker.Heat >= 5)
            {
               gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-99.75f); 
            }
    }
}
