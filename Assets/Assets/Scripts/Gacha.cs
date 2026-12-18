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
    public TMP_Text resultsText;
    private bool GotGreen;
    private bool GotOrange;
    private bool GotPurple;
    private int credits;
    private int results;
    //private Saving saving;

    void Start()
    {
        //saving = gameObject.AddComponent<Saving>();
        //credits = saving.Credits;
        //GotGreen = saving.HasGreen;
        //GotOrange = saving.HasOrange;
        //GotPurple = saving.HasPurple;
        Gacha1.SetActive(false);
        Gacha2.SetActive(false);
        Gacha3.SetActive(false);
        Gacha4.SetActive(false);
        PopUp.SetActive(false);
        creditText.text = "Credits: " + credits.ToString();
        resultsText.text = results.ToString();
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
            //saving.Credits = credits;
            Debug.Log("Money");
        }
        else if ((results > 10) && (results < 15))
        {
            //Green
            Gacha2.SetActive(true);
            if (!GotGreen)
            {
                GotGreen = true;
                //saving.HasGreen = true;
            }
            else if (GotGreen) 
            { 
                credits++;
                //saving.Credits = credits;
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
                //saving.HasOrange = true;
            }
            else if (GotOrange) 
            {
                credits++;
                //saving.Credits = credits;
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
                //saving.HasPurple = true;
            }
            else if (GotPurple)
            {
                credits++;
                //saving.Credits = credits;
            }
            Debug.Log("Purple");
        }
        creditText.text = "Credits: " + credits.ToString();
        resultsText.text = results.ToString();

        Debug.Log(results);
        SaveManager.instance.SaveToFile();
    }
    public void gachaButton() 
    {
        if (credits > 0) 
        {
            credits--;
            //saving.Credits = credits;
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
