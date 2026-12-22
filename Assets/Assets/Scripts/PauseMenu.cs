using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public static bool isPaused;
    public GameObject pauseMenuObject;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pauseMenuObject.SetActive(false);
    }
    private void TogglePause() 
    {
        isPaused = !isPaused;
        if (isPaused)
        {
            Time.timeScale = 0.0f;
            pauseMenuObject.SetActive(true);
        }
        else
        {
            Time.timeScale = 1.0f;
            pauseMenuObject.SetActive(false);
        }   
    }
    public void PauseButton() 
    {
        //remember to link this to pause button
        //Debug.Log("Help me");
        TogglePause();
    }
    public void RetryButton() 
    {
        TogglePause();
        SceneManager.LoadScene("LevelSelect");
    }
    public void LevelButton() 
    {
        TogglePause();
        SceneManager.LoadScene("LevelSelect");
    }
    public void MenuButton() 
    {
        TogglePause();
        SceneManager.LoadScene("MainMenu");
    }
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) 
        {
            TogglePause();
        }
    }
    
}
