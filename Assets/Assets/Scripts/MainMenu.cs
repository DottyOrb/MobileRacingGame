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
    public void GachaButton() 
    {
        SceneManager.LoadScene("ShopSceneGacha");
    }
    public void ShopButton() 
    {
        SceneManager.LoadScene("ShopSceneMain");
    }

}
