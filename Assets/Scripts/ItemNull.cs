using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemNull : Item
{
    // Null item is effectively a work around for null errors. Immediately destroy.
    void Start()
    {
        Destroy(gameObject);
    }
}
