using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelEnd : MonoBehaviour, ISaveData
{
    public GameObject WinScreen;
    public GameObject OneStar;
    public GameObject TwoStar;
    public GameObject ThreeStar;
    public TMP_Text CreditsText;
    public TMP_Text TimerTextHUD;
    public TMP_Text TimerTextEnd;
    private float timerVal;
    private int minutes;
    private int seconds;
    private int credits;
    void Start()
    {
        OneStar.SetActive(false);
        TwoStar.SetActive(false);
        ThreeStar.SetActive(false);
        WinScreen.SetActive(false);
    }
    void Update()
    {
        timerVal += Time.deltaTime;
        seconds = (int)(timerVal%60);//timerval mod 60
        minutes = (int)(timerVal/60);
        TimerTextHUD.text = string.Format("{0:00}:{1:00}",minutes,seconds);
    }
    public void DataLoad(SaveData data)
    {
        this.credits = data.Credits;
    }
    public void DataSave(ref SaveData data)
    {
        data.Credits = this.credits;
    }
    public void ShowScore() 
    {
        WinScreen.SetActive(true);
        Time.timeScale = 0.0f;
        TimerTextEnd.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        if (timerVal < 50)
        {
            OneStar.SetActive(true);
            TwoStar.SetActive(true);
            ThreeStar.SetActive(true);
            CreditsText.text = "You gained 3 credits";
            credits = credits + 3;
        }
        else if (timerVal >= 50 && timerVal < 70)
        {
            OneStar.SetActive(true);
            TwoStar.SetActive(true);
            credits = credits + 2;
        }
        else if (timerVal >= 70 && timerVal <120)
        {
            OneStar.SetActive(true);
            credits++;
        }

    }
    public void RetryButton() 
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene("SampleScene");
    }
    public void LevelButton() 
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene("LevelSelect");
    }
    public void MenuButton() 
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene("MainMenu");
    }
}
