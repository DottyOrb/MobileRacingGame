using System;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;

public class FileHandler
{
    private string fileDir = "";
    private string fileName = "";

    public FileHandler(string fileDir, string fileName)
    {
        this.fileDir = fileDir;
        this.fileName = fileName;
    }
    public SaveData Load() 
    {
        string fullPath = Path.Combine(fileDir, fileName);
        SaveData loadedData = null;
        if (File.Exists(fullPath)) 
        {
            try 
            {
                string dataToLoad = "";
                using (FileStream stream = new FileStream(fullPath, FileMode.Open)) 
                {
                    using (StreamReader reader = new StreamReader(stream)) 
                    { 
                        dataToLoad = reader.ReadToEnd();
                    }
                }

                loadedData = JsonUtility.FromJson<SaveData>(dataToLoad);//deserialize data from json back to c#
            }
            catch (Exception e)
            {
                Debug.LogError("Could not read from file: " + fullPath + "\n" + e);
            }
        }
        return loadedData;
    }
    public void Save(SaveData data)
    {
        string fullPath = Path.Combine(fileDir, fileName);
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
            string dataToStore = JsonUtility.ToJson(data, true); //serialize data from c# to json - Second parameter is whether to format the json file or not

            using (FileStream stream = new FileStream(fullPath, FileMode.Create)) 
            {
                using (StreamWriter writer = new StreamWriter(stream)) 
                { 
                    writer.Write(dataToStore);
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogError("Could not save to file: " + fullPath + "\n" + e);
        }
    }
    //https://youtu.be/aUi9aijvpgs Tutorial used
}
