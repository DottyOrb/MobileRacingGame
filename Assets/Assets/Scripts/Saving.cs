using System.IO;
using UnityEngine;

public class Saving : MonoBehaviour
{
    //my first attempt at saving - superseded by new save system
    private int carColour;
    private bool hasGreen;
    private bool hasOrange;
    private bool hasPurple;
    private int credits;
    public int CarColour { get { return carColour; } set { carColour = value; } }
    public bool HasGreen { get { return hasGreen; } set { hasGreen = value; } }
    public bool HasOrange { get { return hasOrange; } set { hasOrange = value; } }
    public bool HasPurple { get { return hasPurple; } set { hasPurple = value; } }
    public int Credits { get { return credits; } set { credits = value; } }

    void Start()
    {
        LoadFile();
    }
    
    public void LoadFile() 
    {
        string path = Application.persistentDataPath + "/save.txt"; //should look for a save file in Appdata/locallow/AlexCamp
        if (File.Exists(path))
        {
            Debug.Log("File Opened");
        }
        else 
        { 
            File.Create(path);
            Debug.Log("File Created");
        }
    }
    public void SaveFile() 
    {
        Debug.Log("File Saved");
    }
}
