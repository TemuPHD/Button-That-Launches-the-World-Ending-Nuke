using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
public class CLusheL : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        gameObject.transform.position = new Vector3(-996.5f,0.4528618f,gameObject.transform.position.z);
    }
void OnMouseOver() {
    Mouse.current.WarpCursorPosition(new Vector2(Floor.MouseX+20f,Floor.MouseY));
}
    // Update is called once per frame
    void Update()
    {
        if(heatmaker.Heat >= 3)
        {
            if(heatmaker.Heat >= 5)
            {
                gameObject.transform.position = new Vector3(-996.5f,0.4528618f,gameObject.transform.position.z);
            }
            else
            gameObject.transform.position = new Vector3(Pushbackel.appLoach,0,gameObject.transform.position.z);
        }
        else
        {
            gameObject.transform.position = new Vector3(-996.5f,0.4528618f,gameObject.transform.position.z);
        }
    }
}
