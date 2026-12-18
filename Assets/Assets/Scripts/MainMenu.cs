using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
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
        SceneManager.LoadScene("ShopSceneGacha");
    }

}
