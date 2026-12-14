using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Gacha : MonoBehaviour
{
    public GameObject Gacha1;
    public GameObject Gacha2;
    public GameObject Gacha3;
    public GameObject Gacha4;
    public GameObject PopUp;
    public TMP_Text creditText;
    public TMP_Text resultsText;
    public bool GotGreen;
    public bool GotOrange;
    public bool GotPurple;
    public int credits;
    private int results;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Gacha1.SetActive(false);
        Gacha2.SetActive(false);
        Gacha3.SetActive(false);
        Gacha4.SetActive(false);
        PopUp.SetActive(false);
        creditText.text = "Credits: " + credits.ToString();
        resultsText.text = results.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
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
        resultsText.text = results.ToString();

        Debug.Log(results);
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
