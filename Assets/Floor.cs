using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Floor : MonoBehaviour
{
    public static float MouseX;
    public static float MouseY;
    private float Floorheight;
    // Start is called before the first frame update
    void Start()
    {
        gameObject.transform.position = new Vector3(0.25f,-13.64f,-0.75f);
    }
void OnMouseOver() {
    Mouse.current.WarpCursorPosition(new Vector2(MouseX, MouseY+20.64f));
}
    // Update is called once per frame
    void Update()
    {
        Vector3 mousePos = Input.mousePosition;
        MouseX = mousePos.x;
        MouseY = mousePos.y;
        Floorheight = gameObject.transform.position.y;
    
        if(A1.Autoclick == true)
        {
            if(heatmaker.Heat == 5)
            {
                gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y-0.5f,gameObject.transform.position.z);
                transform.Rotate(0, 30f * Time.deltaTime, 0);
                transform.Rotate(30f * Time.deltaTime,0,0);
               transform.Rotate(0,0,30f * Time.deltaTime);
            }
            else{
            if(Floorheight <= -7.5f)
            {
                gameObject.transform.position = new Vector3(0.25f,gameObject.transform.position.y+0.1f,-0.75f);
            }
            }
        }
        else{
            gameObject.transform.position = new Vector3(0.25f,-13.64f,-0.75f);
            transform.eulerAngles = new Vector3(0f, 0f, 0f);

        }
    }
}
