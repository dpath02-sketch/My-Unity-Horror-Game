using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour
{
    public List<RoomScript> safety = new List<RoomScript>();
    public float immunity = 1;
    public player_script player;
    public int itemIndex = -1;
    public float lifeTime = 60;
    // Start is called before the first frame update
    void Start()
    {
        if (itemIndex == -1)
        {
            Debug.LogWarning("You forgot,\nI'm pretty pre-emtive");
            Debug.Break();
        }
    }

    // Update is called once per frame
    void Update()
    {
        immunity -= Time.deltaTime; // Give items immunity so triggers have time to register
        lifeTime -= Time.deltaTime; // Make items despawn after a while. Realised that it's a bit too easy to stockpile
    }

    void LateUpdate()
    {
        if (immunity <= 0 && safety.Count == 0)
        {
            Debug.Log("Voided");
            Destroy(gameObject);
        }
        else if (lifeTime <= 0)
        {
            Debug.Log("Despawned");
            Destroy(gameObject);
        }
    }

    public virtual void Use()
    {
        player.SetHunger(player.GetHunger() + 30);
        if (player.GetHunger() > 60)
        {
            player.SetHunger(60);
        }
    }

    void OnDestroy()
    {
        for (int i = 0; i < safety.Count; i += 1)
        {
            safety[i].GetItems().Remove(this);
        }
        if (player != null)
        {
            player.SetItem(null);
        }
    }
}
