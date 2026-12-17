using System.Globalization;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    private SaveData saveData;
    public static SaveManager instance { get; private set; }

    private void Awake()
    {
        if (instance == null) 
        {
            Debug.LogError("Found more than one SaveManager in the scene");
        }
        instance = this;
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
        if (this.saveData == null) 
        {
            Debug.Log("No data was found. Initializing data to defaults");
            NewGame();
        }
    }

    public void SaveToFile() 
    { 
        
    }

    //https://youtu.be/aUi9aijvpgs Tutorial used
}
