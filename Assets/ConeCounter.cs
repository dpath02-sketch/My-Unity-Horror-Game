using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConeCounter : MonoBehaviour
{
    public int collisions = 0;
    public bool hit = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void LateUpdate()
    {
        hit = false;
        if (collisions != 0)
        {
            hit = true;
            collisions = 0;
        }
    }

    void OnTriggerStay(UnityEngine.Collider other)
    {
        collisions += 1;
    }
}
