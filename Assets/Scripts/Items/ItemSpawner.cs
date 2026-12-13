using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    public List<GameObject> items;
    public List<int> weights;
    private RNG rNG = new RNG();
    // Start is called before the first frame update
    void Start()
    {
        SpawnItem();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SpawnItem()
    {
        GameObject prefab = rNG.WeightedChoice<GameObject>(items, weights);
        GameObject item = Instantiate(prefab, transform.position, transform.rotation);
        Destroy(gameObject);
    }
}
