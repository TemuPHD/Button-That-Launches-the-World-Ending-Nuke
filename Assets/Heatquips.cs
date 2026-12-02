using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Heatquips : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(heatmaker.Heat == 0)
        {
            GetComponent<TextMeshPro>().text = "They say curiosity killed the cat...it actually did a little more than that";
        }
        if(heatmaker.quipheat == 0.5f)
        {
            if(heatmaker.Heat >= 1)
            {
                GetComponent<TextMeshPro>().text = "Move through the empty spots, the windows of these walls are literally just holes";
            }
            else
            GetComponent<TextMeshPro>().text = "You were trying to move the cursor off last second weren't you?";
        }
    }
}
