using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cable : MonoBehaviour
{
    public static bool win = false;
    void OnMouseOver() {
    gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-0.87f);
    if (Input.GetMouseButtonDown(0))
    {
        gameObject.transform.position = new Vector3(-999,-999,gameObject.transform.position.z);
        cable.win = true;
        heatmaker.Heat = 5.1f;
    }
}
private void OnMouseExit()
    {
        gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,-1.13f);
        
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(heatmaker.Heat == 5)
        {
            gameObject.transform.position = new Vector3(0.12f,-6.02f,gameObject.transform.position.z);
        }
        else
        {
            gameObject.transform.position = new Vector3(-999,-999,gameObject.transform.position.z);
        }
    }
}
