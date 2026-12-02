using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class a5 : MonoBehaviour
{
    public static bool Texttime4 = false;
    private bool lock4 = false;
    // Start is called before the first frame update
    void Start()
    {
        gameObject.transform.position = new Vector3(-2.7f,-1.98f,-9999.71f);
    }

    // Update is called once per frame
    void Update()
    {
        if(autoclicknotif.Texttime5 == true)
        {
            if(Nukecodes.worldend == false){
            gameObject.transform.position = new Vector3(-2.7f,-1.98f,-2.71f);
            if(lock4 == false){
            StartCoroutine(WaitForFunction(1f));
            lock4 = true;
            }
            }
            else
            {
                a5.Texttime4 = false;
            }

        }
        else
        {
            gameObject.transform.position = new Vector3(-2.7f,-1.98f,-9999.71f);
            lock4 = false;
        }
    }
    IEnumerator WaitForFunction(float wait)
{
    yield return new WaitForSeconds(wait);
    autoclicknotif.Texttime5 = false;
    a5.Texttime4 = true;
}
}
