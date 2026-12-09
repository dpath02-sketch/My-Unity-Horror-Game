using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.IO;

public class SaveFileHandler
{
    private string saveDirPath = "";
    private string saveFileName = "";

    public SaveFileHandler(string saveDirPath, string saveFileName)
    {
        this.saveDirPath = saveDirPath;
        this.saveFileName = saveFileName;
    }

    public Saves Load()
    {
        string fullPath = Path.Combine(saveDirPath, saveFileName);
        Saves loadedSaves = null;
        if (File.Exists(fullPath))
        {
            try
            {
                string savesToLoad = "";
                using (FileStream stream = new FileStream(fullPath, FileMode.Open))
                {
                    using (StreamReader reader = new StreamReader(stream))
                    {
                        savesToLoad = reader.ReadToEnd();
                    }
                }
                //Data is (hopefully) loaded, now to convert from JSON to Configs
                loadedSaves = JsonUtility.FromJson<Saves>(savesToLoad);
                Debug.Log("Read save from " + fullPath);
            }
            catch (Exception e)
            {
                Debug.Log("Error reading save from file " + fullPath + ": " + e);
            }
        }
        return loadedSaves;
    }

    public void Save(Saves saves)
    {
        string fullPath = Path.Combine(saveDirPath, saveFileName);
        try
        {
            //Make directory incase it don't exist
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
            //Turn Configs (C#) into JSON (JSON)
            string savesToStore = JsonUtility.ToJson(saves, true);
            //Write JSON to file
            using (FileStream stream = new FileStream(fullPath, FileMode.Create))
            {
                using (StreamWriter writer = new StreamWriter(stream))
                {
                    writer.Write(savesToStore);
                }
            }
            Debug.Log("Wrote save to " + fullPath);
        }
        catch (Exception e)
        {
            Debug.Log("Error writing save to file " + fullPath + ": " + e);
        }
    }
}
