using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadTen : MonoBehaviour
{
    [SerializeField] GameObject GetObject1; [SerializeField] GameObject GetObject2;
    // Start is called before the first frame update
    void Start()
    {
        //GetObject2.gameObject.SetActive(false);
        Invoke("CalledTen", 15f);   
    }
    private void CalledTen()
    {
        GetComponent<CutsceneManager>().enabled=(false);
        GetComponent<Fading>().enabled=(false);
        CalledTen2();
    }
    private void CalledTen2()
    {
        GetObject1.gameObject.SetActive(false);
        GetObject2.gameObject.SetActive(false);
        //GetObject2.gameObject.SetActive(true);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
