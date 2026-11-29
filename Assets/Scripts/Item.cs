using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour
{
    private List<RoomScript> safety = new List<RoomScript>();
    private float immunity = 1;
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
}
