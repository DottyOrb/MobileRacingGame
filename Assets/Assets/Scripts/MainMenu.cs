using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void LevelButton() 
    {
        SceneManager.LoadScene("LevelSelect");
    }
    public void customiseButton() 
    {
        SceneManager.LoadScene("CustomiseMenu");
    }
    public void ShopButton() 
    {
        SceneManager.LoadScene("ShopScene");
    }

}
