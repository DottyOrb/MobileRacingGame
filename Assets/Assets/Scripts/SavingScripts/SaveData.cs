using UnityEngine;

[System.Serializable]
public class SaveData
{
    public int Credits;
    public int CarColour;
    public bool GreenUnlocked;
    public bool OrangeUnlocked;
    public bool PurpleUnlocked;
    public float FuelAmount;
    public SaveData() 
    { 
        this.Credits = 5;
        this.CarColour = 0;
        this.GreenUnlocked = false;
        this.OrangeUnlocked = false;
        this.PurpleUnlocked = false;
        this.FuelAmount = 240.0f;
    }
    //https://youtu.be/aUi9aijvpgs Tutorial used
}
