using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditorInternal.Profiling.Memory.Experimental;
using UnityEngine;
//!!! IT IS OF THE UT-MOST IMPORTANCE THAT THE LIST ORDER AND THE ITEM INDEXES ARE COMPATIBLE !!!
public class LordOfItems : MonoBehaviour, ISaves
{
    public static LordOfItems instance{get; private set;}
    public List<GameObject> items;
    private player_script player;
    // Start is called before the first frame update
    void Start()
    {
        if (instance != null)
        {
            Debug.LogWarning("There is only ONE Lord of Items... and it's not me");
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }
        player = FindObjectOfType<player_script>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void LoadSave(Saves saves) //TODO eepy but game is die so yeah write devlog 1st then bewear of unity freeze
    {
        for (int i = 0; i < saves.itemIndexes.Count; i += 0)
        {
            GameObject item = Instantiate(items[saves.itemIndexes[i]], saves.itemPositions[i], saves.itemRotations[i]);
            if (saves.itemHeld[i])
            {
                Item itemOld = player.GetItem();
                player.DropItem(ref itemOld);
                player.SetItem(item.GetComponent<Item>());
                player.GetItem().player = player;
            }
        }
    }
    
    public void SaveSave(ref Saves saves)
    {
        List<GameObject> items = GameObject.FindGameObjectsWithTag("is_item").ToList();
        saves.itemIndexes = new(); // From Now On; new() instead of new List etc.
        saves.itemPositions = new();
        saves.itemRotations = new();
        saves.itemHeld = new();
        for (int i = 0; i < items.Count; i += 1)
        {
            Item item = items[i].GetComponent<Item>();
            saves.itemIndexes.Add(item.itemIndex);
            saves.itemPositions.Add(item.transform.position);
            saves.itemRotations.Add(item.transform.rotation);
            if (player.GetItem() == item)
            {
                saves.itemHeld.Add(true);
            }
            else
            {
                saves.itemHeld.Add(false);
            }
        }
    }
}
