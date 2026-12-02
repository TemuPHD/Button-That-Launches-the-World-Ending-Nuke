using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class quitgame : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        var sphereRenderer = sphere.GetComponent<Renderer>();
        Color customColor = new Color(0f, 0f, 96f, 1.0f);
    }
void OnMouseOver() {
    //Color customColor = new Color(130f, 10f, 101f, 1.0f);
    Color customColor = new Color(255f, 0f, 0f, 1.0f);
    gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,5);
    if (Input.GetMouseButtonDown(0))
    {
        Application.Quit();
    }
}
private void OnMouseExit()
    {
        Color customColor = new Color(140f, 0f, 96f, 1.0f);
        gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,4.7f);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
