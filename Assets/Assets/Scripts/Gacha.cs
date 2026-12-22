using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Gacha : MonoBehaviour, ISaveData
{
    public GameObject Gacha1;
    public GameObject Gacha2;
    public GameObject Gacha3;
    public GameObject Gacha4;
    public GameObject PopUp;
    public TMP_Text creditText;
    private bool GotGreen;
    private bool GotOrange;
    private bool GotPurple;
    private int credits;
    private int results;

    private void Awake()
    {
        
    }
    void Start()
    {
        Gacha1.SetActive(false);
        Gacha2.SetActive(false);
        Gacha3.SetActive(false);
        Gacha4.SetActive(false);
        PopUp.SetActive(false);
        SaveManager.instance.LoadFromFile();//calling like this is potentially causing issues
        creditText.text = "Credits: " + credits.ToString();
    }
    public void DataLoad(SaveData data) 
    { 
        this.credits = data.Credits;
        this.GotGreen = data.GreenUnlocked;
        this.GotOrange = data.OrangeUnlocked;
        this.GotPurple = data.PurpleUnlocked;
    }
    public void DataSave(ref SaveData data) 
    { 
        data.Credits = this.credits;
        data.GreenUnlocked = this.GotGreen;
        data.OrangeUnlocked = this.GotOrange;
        data.PurpleUnlocked = this.GotPurple;
    }
    private void Pull()
    {
        results = Mathf.FloorToInt(Random.Range(0,20));
        PopUp.SetActive(true);
        if (results <= 10) 
        {
            //Money
            Gacha1.SetActive(true);
            credits++;
            Debug.Log("Money");
        }
        else if ((results > 10) && (results < 15))
        {
            //Green
            Gacha2.SetActive(true);
            if (!GotGreen)
            {
                GotGreen = true;
            }
            else if (GotGreen) 
            { 
                credits++;
            }
            Debug.Log("Green");
        }
        else if ((results >= 15) && (results < 19))
        {
            //Orange
            Gacha3.SetActive(true);
            if (!GotOrange)
            {
                GotOrange = true;
            }
            else if (GotOrange) 
            {
                credits++;
            }
            Debug.Log("Orange");
        }
        else if (results >= 19)
        {
            //Purple - very rare
            Gacha4.SetActive(true);
            if (!GotPurple)
            {
                GotPurple = true;
            }
            else if (GotPurple)
            {
                credits++;
            }
            Debug.Log("Purple");
        }
        creditText.text = "Credits: " + credits.ToString();

        Debug.Log(results);
        SaveManager.instance.SaveToFile(); //calls to save using the new system
    }
    public void gachaButton() 
    {
        if (credits > 0) 
        {
            credits--;
            Pull();
        }
    }
    public void exitbutton() 
    { 
        PopUp.SetActive(false);
        Gacha1.SetActive(false);
        Gacha2.SetActive(false);
        Gacha3.SetActive(false);
        Gacha4.SetActive(false);
    }
    public void homeButton() 
    {
        SceneManager.LoadScene("MainMenu");
    }

}
