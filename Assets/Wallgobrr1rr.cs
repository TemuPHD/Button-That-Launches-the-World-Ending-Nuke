using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
public class Wallgobrr1rr : MonoBehaviour
{
    public static float brickslide = 0;
    public static int disablewar = 0;
    public static bool burronchange = false;
    // Start is called before the first frame update
    void Start()
    {
     gameObject.transform.position = new Vector3(34.62f,gameObject.transform.position.y,-0.75f);
     Wallgobrr1rr.disablewar = Random.Range(1,7);
    }
void OnMouseOver() {
    Mouse.current.WarpCursorPosition(new Vector2(Floor.MouseX-20f,Floor.MouseY));
}
void OnMouseExit()
    {
        if(Floor.MouseX <= brickslide+34.62f)
        {
            Mouse.current.WarpCursorPosition(new Vector2(brickslide+34.62f,Floor.MouseY));
        }
    }
    // Update is called once per frame
    void Update()
    {
        brickslide = gameObject.transform.position.x;
        if(heatmaker.Heat >= 1.1)
        {
            if(brickslide >= 0.17)
            {
               gameObject.transform.position = new Vector3(brickslide-0.2f,gameObject.transform.position.y,-0.75f);
               burronchange = false;
            }
            else
            {
                gameObject.transform.position = new Vector3(34.62f,gameObject.transform.position.y,-0.75f);
                Wallgobrr1rr.disablewar = Random.Range(1,7); 
                burronchange = true;
            }
        }
        else
        {
            gameObject.transform.position = new Vector3(34.62f,gameObject.transform.position.y,-0.75f);
        }
        if(Wallgobrr1rr.disablewar == 1)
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
