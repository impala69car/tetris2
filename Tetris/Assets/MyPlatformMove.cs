using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MyPlatformMove : MonoBehaviour
{
    private bool stopAnim = false;
    [SerializeField] private Vector3 getNewPostition = new Vector3(4.96f, 4.23f, 1.17f);
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Vector3.Distance(transform.position, GameObject.FindGameObjectWithTag("Player").transform.position) < 1f &&
            stopAnim == false)
        {
            transform.position = getNewPostition;
        }
    }
}
