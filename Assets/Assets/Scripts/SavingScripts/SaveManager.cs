using System.Globalization;
using UnityEngine;
using System.Linq;
using System.Collections.Generic;

public class SaveManager : MonoBehaviour
{
    private string fileName = "Save.json";

    private SaveData saveData;
    private List<ISaveData> saveObjects;
    private FileHandler FileHandler;
    public static SaveManager instance { get; private set; }

    private void Awake()
    {
        if (instance != null) 
        {
            Debug.LogError("Found more than one SaveManager in the scene");
        }
        instance = this;
        this.FileHandler = new FileHandler(Application.persistentDataPath, fileName);//moving these two up to hopefully stop theNullReferenceException in LevelSelect.cs - if it doesn't work move it back down.
        this.saveObjects = FindAllSaveObjects();
    }
    
    private void Start()
    {
        
        LoadFromFile();
    }
    public void NewGame() 
    { 
        this.saveData = new SaveData();
    }

    public void LoadFromFile() 
    {
        this.saveData = FileHandler.Load();
        if (this.saveData == null) 
        {
            Debug.Log("No data was found. Initializing data to defaults");
            NewGame();
        }
        foreach (ISaveData saveObj in saveObjects) 
        {
            saveObj.DataLoad(saveData);
        }
        Debug.Log("Loaded credits: " + saveData.Credits);
    }

    public void SaveToFile() 
    {
        foreach (ISaveData saveObj in saveObjects) 
        { 
            saveObj.DataSave(ref saveData);
        }
        Debug.Log("Saved Credits: " + saveData.Credits);

        FileHandler.Save(saveData);
    }

    private List<ISaveData> FindAllSaveObjects() 
    {
        //IEnumerable<ISaveData> saveObjects = FindObjectsOfType<MonoBehaviour>().OfType<ISaveData>(); // 0utdated and replaced
        IEnumerable<ISaveData> saveObjects = FindObjectsByType<MonoBehaviour>(sortMode:FindObjectsSortMode.InstanceID).OfType<ISaveData>();//default sort mode of old method is instantID - https://docs.unity.com/en-us/engine/7000.0/script-reference/unityengine/object/findobjectsoftype
        return new List<ISaveData>(saveObjects);
    }

    //https://youtu.be/aUi9aijvpgs Tutorial used
}
