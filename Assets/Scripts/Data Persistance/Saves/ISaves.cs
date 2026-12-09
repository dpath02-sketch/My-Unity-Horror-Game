using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ISaves
{
    void LoadSave(Saves saves);
    void SaveSave(ref Saves saves);
}
