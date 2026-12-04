using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour
{
    public List<RoomScript> safety = new List<RoomScript>();
    public float immunity = 1;
    public player_script player;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        immunity -= Time.deltaTime; // Give items immunity so triggers have time to register
        if (gameObject.name.Contains("Apple"))
        {
            Debug.Log(safety.Count.ToString() + ", " + immunity.ToString("0.00"));
        }
    }

    void LateUpdate()
    {
        if (immunity <= 0 && safety.Count == 0)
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
    }
}
