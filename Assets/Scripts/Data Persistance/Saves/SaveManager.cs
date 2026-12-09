using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.IO;

public class SaveManager : MonoBehaviour
{
    [Header("File Storage Config")]
    [SerializeField] private string fileName;
    private Saves saves;
    private List<ISaves> saveUsers;
    private SaveFileHandler saveFileHandler;
    public static SaveManager instance { get; private set; }

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogError("no. Config Managers in scene > 1");
        }
        instance = this;
    }

    public void NewConfigs()
    {
        this.saves = new Saves();
    }

    public void LoadSave()
    {
        //load from file
        this.saves = saveFileHandler.Load();
        //No configs? defaults 4 u
        if (this.saves == null)
        {
            Debug.Log("No Saves. Creating one...");
            NewSave();
        }
        //send configs to objects to load
        foreach (ISaves saveUser in  saveUsers)
        {
            saveUser.LoadSave(saves);
        }
        Debug.Log("Loaded:\n" + saves.ToString());
    }

    public void SaveSave()
    {
        //send configs to objects to change
        foreach (ISaves saveUser in  saveUsers)
        {
            saveUser.SaveSave(ref saves);
        }
        Debug.Log("Saved:\n" + saves.ToString());
        //save to file
        saveFileHandler.Save(saves);
    }

    //When to load / save
    void Start()
    {
        //TODO before shipping swap "Application.persistantDataPath" w. "Path.Combine(Application.dataPath, "PersistantData", "Configs")" so configs are stored in game directory, not where-ever the hell unity decides
        this.saveFileHandler = new SaveFileHandler(Application.persistentDataPath, fileName);
        this.saveUsers = FindAllSaveUsers();
        LoadSave();
    }

    void OnApplicationQuit()
    {
        this.saveUsers = FindAllSaveUsers();
        SaveSave();
    }

    //Find all the objects who need configs
    private List<ISaves> FindAllSaveUsers()
    {
        IEnumerable<ISaves> saveUsers = FindObjectsOfType<MonoBehaviour>().OfType<ISaves>();
        return new List<ISaves>(saveUsers);
    }
}
