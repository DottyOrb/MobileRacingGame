using UnityEngine;

[System.Serializable]
public class SaveData
{
    public int Credits;
    public int CarColour;
    public bool HasGreen;
    public bool HasOrange;
    public bool HasPurple;
    public SaveData() 
    { 
        this.Credits = 5;
        this.CarColour = 0;
        this.HasGreen = false;
        this.HasOrange = false;
        this.HasPurple = false;
    }
    //https://youtu.be/aUi9aijvpgs Tutorial used
}
