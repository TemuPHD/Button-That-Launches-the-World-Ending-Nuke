using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
public class Wallgobrr1ll : MonoBehaviour
{
    public static bool butonchange = false;
    public static float brickslide = 0;
    public static int disablewal = 0;
    // Start is called before the first frame update
    void Start()
    {
     gameObject.transform.position = new Vector3(-34.09f,gameObject.transform.position.y,-0.75f);
     Wallgobrr1ll.disablewal = Random.Range(1,7);
    }
void OnMouseOver() {
    Mouse.current.WarpCursorPosition(new Vector2(Floor.MouseX+20f,Floor.MouseY));
}
void OnMouseExit()
    {
        if(Floor.MouseX <= Wallgobrr1ll.brickslide-19.5f)
        {
            Mouse.current.WarpCursorPosition(new Vector2(Wallgobrr1ll.brickslide-19.5f,Floor.MouseY));
        }
    }
    // Update is called once per frame
    void Update()
    {
        Wallgobrr1ll.brickslide = gameObject.transform.position.x;
        if(heatmaker.Heat >= 1.1)
        {
            if(Wallgobrr1ll.brickslide <= 0.17)
            {
               gameObject.transform.position = new Vector3(Wallgobrr1ll.brickslide+0.2f,gameObject.transform.position.y,-0.75f);
               Wallgobrr1ll.butonchange = false;
            }
            else
            {
                gameObject.transform.position = new Vector3(-34.09f,gameObject.transform.position.y,-0.75f);
                Wallgobrr1ll.disablewal = Random.Range(1,7); 
                Wallgobrr1ll.butonchange = true;
            }
        }
        else
        {
            gameObject.transform.position = new Vector3(-34.09f,gameObject.transform.position.y,-0.75f);
        }
        if(Wallgobrr1ll.disablewal == 1)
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
