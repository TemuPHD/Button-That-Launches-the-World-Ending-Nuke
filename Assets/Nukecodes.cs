using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Nukecodes : MonoBehaviour
{
    public static bool worldend = false;
    // Start is called before the first frame update
    void Start()
    {
        GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        var sphereRenderer = sphere.GetComponent<Renderer>();
        Color customColor = new Color(255f, 0f, 0f, 1.0f);
    }
void OnMouseOver() {
    if(worldend == false){
    Color customColor = new Color(198f, 31f, 31f, 1.0f);
    gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-1.1544891f);
    }
    if (Input.GetMouseButtonDown(0))
    {
        Nukecodes.worldend = true;
        gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-0.9544891f);
        Color customColor = new Color(190f, 35f, 35f, 1.0f);
        
    }
}
private void OnMouseExit()
    {
        if(worldend == false){
        Color customColor = new Color(255f, 0f, 0f, 1.0f);
        gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-1.244891f);
        }
    }

    // Update is called once per frame
    void Update()
    {
    
    }
}
