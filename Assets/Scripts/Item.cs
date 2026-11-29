using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour
{
    private List<RoomScript> safety = new List<RoomScript>();
    private float immunity = 1;
    private player_script player;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        immunity -= Time.deltaTime; // Give items immunity so triggers have time to register
    }

    void LateUpdate()
    {
        if (immunity <= 0 && safety.Count == 0)
        {
            Debug.Log("Despawned");
            Destroy(gameObject);
        }
    }

    public void Use()
    {
        player.SetHunger(player.GetHunger() + 30);
        if (player.GetHunger() > 60)
        {
            player.SetHunger(60);
        }
    }

    public List<RoomScript> GetSafety()
    {
        return safety;
    }

    public void SetSafety(List<RoomScript> value)
    {
        safety = value;
    }

    public void SetImmunity(float value)
    {
        immunity = value;
    }

    public void SetPlayer(player_script value)
    {
        player = value;
    }
}
