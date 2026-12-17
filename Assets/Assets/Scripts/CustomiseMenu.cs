using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CustomiseMenu : MonoBehaviour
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
    private Saving saving;
    void Start()
    {
        saving = gameObject.AddComponent<Saving>();
        carColour = saving.CarColour;
        greenUnlocked = saving.HasGreen;
        orangeUnlocked = saving.HasOrange;
        purpleUnlocked = saving.HasPurple;
        warning.SetActive(false);
        aesthetics();
        Debug.Log("test2");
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
        saving.CarColour = carColour;
    }
    public void BlueButton() 
    {
        carColour = 0;
        aesthetics();
        blueCarImages.SetActive(true);
    }
    public void GreenButton()
    {
        if (greenUnlocked)
        {
            carColour = 1;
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
        SceneManager.LoadScene("MainMenu");
    }
}
