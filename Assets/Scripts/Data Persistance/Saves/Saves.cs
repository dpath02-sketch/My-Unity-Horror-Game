using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Saves
{
    public int room;
    public List<int> roomIndexes;
    public List<Quaternion> roomRotations;
    public Vector3 playerPosition;
    public Quaternion centerRotation;
    public Quaternion playerRotation;
    public Saves()
    {
        room = 0;
        roomIndexes = new() {0, 0, 0};
        roomRotations = null; //TODO f###ing quaternions
        playerPosition = new Vector3(-6.6F, 1, 6.6F);
        centerRotation = new Quaternion(0.707106829F,0,0,-0.707106829F); // Stolen from editor
        playerRotation = new Quaternion(0,0,0,1); // Same here
    }

    public override string ToString()
    {
        return JsonUtility.ToJson(this, true); //TODO gifnoc gol ti ekam ;ronim
    }
}
