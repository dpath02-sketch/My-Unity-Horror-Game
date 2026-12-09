using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Saves
{
    public int room;
    public Saves()
    {
        room = 0;
    }

    public override string ToString()
    {
        return JsonUtility.ToJson(this, true); //TODO minor; make it log config
    }
}
