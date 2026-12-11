using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Saves
{
    public int room;
    public List<int> roomIndexes;
    public List<Quaternion> roomRotations;
    public Saves()
    {
        room = 0;
        roomIndexes = new() {0, 0, 0};
        roomRotations = null; //TODO f###ing quaternions
    }

    public override string ToString()
    {
        return JsonUtility.ToJson(this, true); //TODO minor; make it log config
    }
}
