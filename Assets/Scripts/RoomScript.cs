using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class RoomScript : MonoBehaviour
{
    public GameObject room;
    // public string roomType;
    public int roomPrefab;
    public bool fromSave = false;
    private List<Item> itemRefs = new List<Item>();
    private player_script playerRef = null;
    // Awake is called before Start, so I can make sure the object get's destroyed before it spawns items
    void Awake()
    {
        if (fromSave)
        {
            List<ItemSpawner> spawners = room.GetComponentsInChildren<ItemSpawner>().ToList();
            for (int i = 0; i < spawners.Count; i += 1)
            {
                Destroy(spawners[i].gameObject);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "is_item")
        {
            Item otherScript = other.GetComponent<Item>(); // Finally taking on some better coding habbits
            otherScript.safety.Add(this);
            itemRefs.Add(otherScript);
            otherScript.immunity = 1;
        }
        else if (other.tag == "is_player")
        {
            player_script otherScript = other.GetComponent<player_script>();
            otherScript.GetSafety().Add(this);
            playerRef = otherScript;
            otherScript.voidImmunity = 1;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.tag == "is_item")
        {
            Item otherScript = other.GetComponent<Item>();
            otherScript.safety.Remove(this);
            itemRefs.Remove(otherScript);
            otherScript.immunity = 1;
        }
        else if (other.tag == "is_player")
        {
            player_script otherScript = other.GetComponent<player_script>();
            otherScript.GetSafety().Remove(this);
            playerRef = null;
            otherScript.voidImmunity = 1;
        }
    }

    void OnDestroy()
    {
        for (int i = 0; i < itemRefs.Count; i += 1)
        {
            Item item = itemRefs[i];
            if (item.GetComponent<Collider>().enabled == true) // Potential edge case
            {
                item.safety.Remove(this);
            }
        }
        if (playerRef != null)
        {
            playerRef.GetSafety().Remove(this);
        }
    }

    public void RotateItems()
    {
        for (int i = 0; i < itemRefs.Count; i += 1)
        {
            itemRefs[i].transform.RotateAround(transform.position, new Vector3(0, 1, 0), 90);
        }
    }

    public List<Item> GetItems()
    {
        return itemRefs;
    }

    public void SetItems(List<Item> value)
    {
        itemRefs = value;
    }
}
