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
    public float playerHunger;
    public float playerStamina; // Yes I'm seriously making the player wait for stamina; imagine the speedruns (which would probably take advantage of the serveral other save scum mechanics the game has)
    public List<int> itemIndexes;
    public List<Vector3> itemPositions;
    public List<Quaternion> itemRotations;
    public List<bool> itemHeld;
    //TODO public List<???> itemOther; other item data
    public Saves()
    {
        room = 0;
        roomIndexes = new() {0, 0, 0};
        roomRotations = null; //TODO f###ing quaternions
        playerPosition = new Vector3(-6.6F, 1, 6.6F);
        centerRotation = new Quaternion(0.707106829F, 0, 0, -0.707106829F); // Stolen from editor
        playerRotation = new Quaternion(0,0,0,1); // Same here
        playerHunger = 45;
        playerStamina = 0;
        itemIndexes = new() {2}; // Apparently comments disapear now so I have the make the joke again... From Now On... meh
        itemPositions = new() {new Vector3(1, 2, 0)};
        itemRotations = new() {new Quaternion(0, 0, 0, 1)};
        itemHeld = new() {false};
    }

    public override string ToString()
    {
        return JsonUtility.ToJson(this, true); //TODO gifnoc gol ti ekam ;ronim
    }
}
