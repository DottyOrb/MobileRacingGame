using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelect : MonoBehaviour
{
    public GameObject WarningPopUp;
    void Start()
    {
        WarningPopUp.SetActive(false);
    }
    public void HomeButton() 
    {
        SceneManager.LoadScene("MainMenu");
    }
    public void LevelOne() 
    {
        SceneManager.LoadScene("SampleScene");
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
    }
}
