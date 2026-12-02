using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class A4 : MonoBehaviour
{
    public static bool Texttime3 = false;
    private bool lock3 = false;
    // Start is called before the first frame update
    void Start()
    {
        gameObject.transform.position = new Vector3(-2.7f,-1.98f,-9999.71f);
    }

    // Update is called once per frame
    void Update()
    {
        if(a5.Texttime4 == true)
        {
            if(Nukecodes.worldend == false){
            gameObject.transform.position = new Vector3(-2.7f,-1.98f,-2.71f);
            if(lock3 == false){
            StartCoroutine(WaitForFunction(1f));
            lock3 = true;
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
            lock3 = false;
        }
    }
    IEnumerator WaitForFunction(float wait)
{
    yield return new WaitForSeconds(wait);
    a5.Texttime4 = false;
    A4.Texttime3 = true;
}
}
