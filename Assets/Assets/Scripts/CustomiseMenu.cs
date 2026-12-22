using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CustomiseMenu : MonoBehaviour, ISaveData
{
    private bool greenUnlocked;
    private bool orangeUnlocked;
    private bool purpleUnlocked;
    private int carColour;
    public GameObject blueCarImages;
    public GameObject greenCarImages;
    public GameObject orangeCarImages;
    public GameObject purpleCarImages;
    public GameObject warning;
    public TMP_Text CarTxt;
    private string ColourString;
    void Start()
    {
        SaveManager.instance.LoadFromFile();
        warning.SetActive(false);
        aesthetics();
    }
    private void aesthetics() 
    {
        blueCarImages.SetActive(false);
        greenCarImages.SetActive(false);
        orangeCarImages.SetActive(false);
        purpleCarImages.SetActive(false);
        if (carColour <= 0 || carColour >= 4) 
        { 
            ColourString = "Blue"; 
        }
        if (carColour == 1)
        {
            ColourString = "Green";
        }
        if (carColour == 2)
        {
            ColourString = "Orange";
        }
        if (carColour == 3)
        {
            ColourString = "Purple";
        }
        CarTxt.text = "Current Car: " + ColourString;
        Debug.Log("Test1");
    }
    public void DataLoad(SaveData data) 
    {
        this.greenUnlocked = data.GreenUnlocked;
        this.orangeUnlocked = data.OrangeUnlocked;
        this.purpleUnlocked = data.PurpleUnlocked;
        this.carColour = data.CarColour;
    }
    public void DataSave(ref SaveData data) 
    { 
        data.CarColour = this.carColour;
    }

    public void BlueButton() 
    {
        carColour = 0;
        //SaveManager.instance.SaveToFile();
        aesthetics();
        blueCarImages.SetActive(true);
    }
    public void GreenButton()
    {
        if (greenUnlocked)
        {
            carColour = 1;
            //SaveManager.instance.SaveToFile();
            aesthetics();
            greenCarImages.SetActive(true);
        }
        else if (!greenUnlocked) 
        { 
            warning.SetActive(true); 
        }
    }
    public void OrangeButton()
    {
        if (orangeUnlocked)
        {
            carColour = 2;
            //SaveManager.instance.SaveToFile();
            aesthetics();
            orangeCarImages.SetActive(true);
        }
        else if (!orangeUnlocked) 
        { 
            warning.SetActive(true); 
        }
    }
    public void PurpleButton()
    {
        if (purpleUnlocked)
        {
            carColour = 3;
            //SaveManager.instance.SaveToFile();
            aesthetics();
            purpleCarImages.SetActive(true);
        }
        else if (!purpleUnlocked) 
        { 
            warning.SetActive(true); 
        }
    }
    public void CloseButton() 
    {
        aesthetics();
        warning.SetActive(false);
    }
    public void HomeButton()
    {
        SaveManager.instance.SaveToFile();//this should be the only save operation needed
        SceneManager.LoadScene("MainMenu");
    }
}
