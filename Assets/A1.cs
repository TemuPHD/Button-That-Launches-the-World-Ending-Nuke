using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class A1 : MonoBehaviour
{
    public static bool Autoclick = false;
    private bool lock3 = false;
    // Start is called before the first frame update
    void Start()
    {
        gameObject.transform.position = new Vector3(-2.7f,-1.98f,-9999.71f); 
    }

    // Update is called once per frame
    void Update()
    {
        if(A2.Texttime == true)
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
                A2.Texttime = false;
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
    A2.Texttime = false;
    A1.Autoclick = true;
}
}
