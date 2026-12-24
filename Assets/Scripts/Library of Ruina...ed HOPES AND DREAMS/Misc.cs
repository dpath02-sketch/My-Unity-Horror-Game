using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Misc
{
    public int RaycastFilterAndReturnFirstIndex(RaycastHit[] hits) // Call me Elon Musk with these names >:); P.S. Nope apparently there are longer built-in function names <:(
    {
        float hitDist = float.PositiveInfinity;
        int hitIndex = -1;
        for (int i = 0; i < hits.Count<RaycastHit>(); i += 1)
        {
            // Multi-task! filter out triggers and sort it :)
            if (hits[i].collider.isTrigger == false && hits[i].distance < hitDist)
            {
                hitIndex = i;
                hitDist = hits[i].distance;
            }
        }
        return hitIndex;
    }
}
