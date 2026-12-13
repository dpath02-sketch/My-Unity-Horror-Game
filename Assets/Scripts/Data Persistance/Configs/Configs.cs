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
    public float volumeMusic;

    public Configs() //TODO music value keeps reseting. check and fix pls
    {
        this.turnRateConfig = 53;
        this.fovConfig = 90; // would've done 120 but most people consider that too high so i did the middle of the slider (low as 60)
        this.sprintToggle = true;
        this.volume = 100;
        this.volumeMusic = 100; // again, would've done 50 but it's standard to do all 100
    }

    public override string ToString()
    {
        return JsonUtility.ToJson(this, true); //TODO minor; make it log config
    }
}
