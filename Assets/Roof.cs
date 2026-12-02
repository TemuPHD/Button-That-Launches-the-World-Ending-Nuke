using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Roof : MonoBehaviour
{
    private float Floorheight;
    // Start is called before the first frame update
    void Start()
    {
        gameObject.transform.position = new Vector3(0.25f,16.9f,-0.75f);
    }
void OnMouseOver() {
    Mouse.current.WarpCursorPosition(new Vector2(Floor.MouseX, (Floorheight*41f)-16.9f));
}
    // Update is called once per frame
    void Update()
    {
        Floorheight = gameObject.transform.position.y;
    
        if(A1.Autoclick == true)
        {
            if(Floorheight >= 8.52f)
            {
                gameObject.transform.position = new Vector3(0.25f,gameObject.transform.position.y-0.1f,-0.75f);
            }
        }
        else{
            gameObject.transform.position = new Vector3(0.25f,16.9f,-0.75f);
        }
    }
}
