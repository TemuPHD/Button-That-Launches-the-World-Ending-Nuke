using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Nukecodes : MonoBehaviour
{
    public static bool worldend = false;
    public static bool goleft = false;
    // Start is called before the first frame update
    void Start()
    {
        GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        var sphereRenderer = sphere.GetComponent<Renderer>();
        Color customColor = new Color(255f, 0f, 0f, 1.0f);
    }
void OnMouseOver() {
    if(cable.win == false){
    
    Color customColor = new Color(198f, 31f, 31f, 1.0f);
    gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-1.1544891f);
    
    if (Input.GetMouseButtonDown(0))
    {
        Nukecodes.worldend = true;
    }
    if(A1.Autoclick == true)
        {
            Nukecodes.worldend = true;
        }
    }
}
private void OnMouseExit()
    {
        
        Color customColor = new Color(255f, 0f, 0f, 1.0f);
        gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-1.244891f);
        
    }

    // Update is called once per frame
    void Update()
    {
        if(heatmaker.Heat == 4)
        {
            if(Nukecodes.goleft == true)
            {
                gameObject.transform.position = new Vector3(gameObject.transform.position.x-0.01f,gameObject.transform.position.y,gameObject.transform.position.z);
            }
            else
            gameObject.transform.position = new Vector3(gameObject.transform.position.x+0.01f,gameObject.transform.position.y,gameObject.transform.position.z);
        }
        else
        {
            gameObject.transform.position = new Vector3(0.1158905f,0.4528618f,gameObject.transform.position.z);
        }
    }
}
