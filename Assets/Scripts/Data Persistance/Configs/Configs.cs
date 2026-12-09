using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Configs
{
    public float turnRateConfig;
    public float fovConfig;
    public bool sprintToggle;
    public float volume;

    public Configs()
    {
        this.turnRateConfig = 53;
        this.fovConfig = 90; //would've done 120 but most people consider that too high so i did the middle of the slider (low as 60)
        this.sprintToggle = true;
        this.volume = 100;
    }

    public override string ToString()
    {
        return JsonUtility.ToJson(this, true); //TODO minor; make it log config
    }
}
