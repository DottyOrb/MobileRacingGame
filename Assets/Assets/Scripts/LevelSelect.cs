using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelect : MonoBehaviour, ISaveData
{
    public GameObject WarningPopUp;
    public GameObject FuelPopUp;
    private float fuel;
    public TMP_Text FuelText;
    private void Awake()
    {
        SaveManager.instance.LoadFromFile();
        SaveManager.instance.SaveToFile();//I put this here to force create the save file if it doesn't already exist
    }
    void Start()
    {
        WarningPopUp.SetActive(false);
        FuelPopUp.SetActive(false);
        FuelText.text = "Fuel: "+fuel.ToString();
    }
    public void DataLoad(SaveData data)
    {
        this.fuel = data.FuelAmount;
    }
    public void DataSave(ref SaveData data)
    {
        data.FuelAmount = this.fuel;
    }
    public void HomeButton() 
    {
        SceneManager.LoadScene("MainMenu");
    }
    public void LevelOne() 
    {
        Debug.Log(fuel);
        if (fuel <= 0)
        {
            FuelPopUp.SetActive(true);
        }
        else 
        { 
            SceneManager.LoadScene("SampleScene");
        }
    }
    public void LevelTwo() 
    {
        //SceneManager.LoadScene("LevelTwo");
    }
    public void FakeButtons() 
    {
        WarningPopUp.SetActive(true);
    }
    public void closeButton() 
    {
        WarningPopUp.SetActive(false);
        FuelPopUp.SetActive(false);
    }
}
