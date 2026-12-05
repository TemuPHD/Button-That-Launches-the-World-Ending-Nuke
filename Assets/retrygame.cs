using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class retrygame : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }
void OnMouseOver() {
    gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,5);
    if (Input.GetMouseButtonDown(0))
    {
        heatmaker.quipneed = false;
        Nukecodes.worldend = false;
        Nukefall.losescreen = false;
        Nukefall.NUKED = false;
        heatmaker.Heat = 0;
        A1.Autoclick = false;
        heatmaker.quipheat = 0;
        Pushbacker.appRoach = 70;
        Pushbackel.appLoach = -70;
        cable.win = false;
        lookbeforewin.truewin = false;
        buttonholder.audiolock = false;
    }
}
private void OnMouseExit()
    {
        gameObject.transform.position = new Vector3(gameObject.transform.position.x,gameObject.transform.position.y,4.7f);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
