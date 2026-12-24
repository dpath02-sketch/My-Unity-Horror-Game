using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyLight : MonoBehaviour
{
    List<Light> lights = new();
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "is_light")
        {
            Light light = other.GetComponent<Light>();
            if(light != null)
            {
                light.intensity = light.intensity / 2;
                lights.Add(light);
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.tag == "is_light")
        {
            Light light = other.GetComponent<Light>();
            if (light != null)
            {
                light.intensity = light.intensity * 2;
                lights.Remove(light);
            }
        }
    }

    void OnDestroy()
    {
        for (int i = 0; i < lights.Count; i += 1)
        {
            if (lights[i] != null)
            {
                lights[i].intensity = lights[i].intensity * 2;
            }
        }
    }
}
