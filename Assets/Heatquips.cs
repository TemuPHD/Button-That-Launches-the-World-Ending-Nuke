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
        if(heatmaker.Heat >= 0f)
        {
            if(heatmaker.quipheat >= 0.5f)
        {
            if(heatmaker.Heat >= 1f)
            {
                if(heatmaker.Heat >= 2f)
                {
                    if(heatmaker.Heat >= 3f)
                        {
                            if(heatmaker.Heat >= 4f)
                            {
                                if(heatmaker.Heat >= 5f)
                                {
                                    GetComponent<TextMeshPro>().text = "All you had to do was snap the cable, how could you fail at this? There was no pressure left.."; 
                                }
                                else
                               GetComponent<TextMeshPro>().text = "You are so close to being able save humanity just hold on a little longer"; 
                            }
                            else
                            GetComponent<TextMeshPro>().text = "Spam clicking the yellow button sends the wall back, make sure to not let the wall get on screen or everything gets harder";
                        }
                        else
                    GetComponent<TextMeshPro>().text = "Don't worry the mini buttons don't nuke the world, instead they open the gates so you can go through the walls";
                }
                else
                GetComponent<TextMeshPro>().text = "Move through the empty spots, the windows of these walls are literally just holes";
            }
            else
            GetComponent<TextMeshPro>().text = "You were trying to move the cursor off last second weren't you?";
        }
            else
            GetComponent<TextMeshPro>().text = "They say curiosity killed the cat...it actually did a little more than that";
        }
        
    }
}
