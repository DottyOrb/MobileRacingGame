using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ShopScript : MonoBehaviour, ISaveData
{
    private int credits;
    public TMP_Text CreditText;
    public GameObject AdPopUp;
    public GameObject AdCloseButton;
    public TMP_Text adTimer;
    public TMP_Text PurchaseMessage;
    public GameObject PurchasePopUp;
    public GameObject FuelPopUp;
    private void Awake() 
    {
        
    }
    void Start() 
    {
        AdCloseButton.SetActive(false);
        AdPopUp.SetActive(false);
        PurchasePopUp.SetActive(false);
        FuelPopUp.SetActive(false);
        SaveManager.instance.LoadFromFile();
        CreditText.text = "Credits: " + credits.ToString();
    }
    public void DataLoad(SaveData data) 
    {
        this.credits = data.Credits;
    }
    public void DataSave(ref SaveData data) 
    { 
        data.Credits = this.credits;
    }
    private IEnumerator ShowAdvert() 
    {
        AdPopUp.SetActive(true);
        for (int i = 5; i >= 0; i--)
        {
            yield return new WaitForSeconds(1.0f);
            adTimer.text = "Closes In... " +i.ToString();
        }
        AdCloseButton.SetActive(true);
    }
    public void PurchaseButton1() 
    {
        PurchasePopUp.SetActive(true);
        PurchaseMessage.text = "You Bought A Credit!";
        credits = credits + 1;
    }
    public void PurchaseButton11()
    {
        PurchasePopUp.SetActive(true);
        PurchaseMessage.text = "You Bought 10 Credits!\n+1 Bonus Credit!";
        credits = credits + 11;
    }
    public void PurchaseButton60()
    {
        PurchasePopUp.SetActive(true);
        PurchaseMessage.text = "You Bought 50 Credits!\n+10 Bonus Credits";
        credits = credits + 60;
    }
    public void PurchaseButton150()
    {
        PurchasePopUp.SetActive(true);
        PurchaseMessage.text = "You Bought 100 Credits!\n+50 Bonus Credits";
        credits = credits + 150;
    }
    public void PurchaseClose() 
    {
        SaveManager.instance.SaveToFile();
        PurchasePopUp.SetActive(false);
        FuelPopUp.SetActive(false);
    }
    public void HomeButton() 
    {
        SaveManager.instance.SaveToFile();
        SceneManager.LoadScene("MainMenu");
    }
    public void AdClose() 
    {
        credits++;
        AdCloseButton.SetActive(false);
        AdPopUp.SetActive(false);
    }
    public void AdvertButton() //watch an ad for 1 free credit
    {
        StartCoroutine(ShowAdvert());
    }
    public void RefillButton() 
    { 
        credits--;
    }

}
