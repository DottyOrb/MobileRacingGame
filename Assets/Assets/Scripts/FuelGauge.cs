using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class FuelGauge : MonoBehaviour, ISaveData
{
    private Transform NeedleTransform;
    public GameObject Needle;
    private float fuel;
    public TMP_Text FuelText;
    public bool IsRacing;

    private void Awake()
    {
        SaveManager.instance.LoadFromFile();
    }
    private void Start()
    {
        NeedleTransform = Needle.transform;
        try
        {
            GameObject PlayerExists = GameObject.FindGameObjectWithTag("Player");
            if (PlayerExists != null) { IsRacing = true; }
        }
        catch 
        { 
            IsRacing = false;
        }
    }

    private void Update()
    {
        if (IsRacing && fuel > 0)//checks whether in a race so it doesn't drain on the shop or level select scenes - makes sure it can't go below zero.
        {
            fuel = Mathf.Max(0, fuel - 1.0f * Time.deltaTime);//reduces the fuel by 1.0/s when in a race, giving you 240 seconds (4 minutes) before you have to refuel - in a finished game this would be drain more slowly, and it would refill over time, even while away
        }
        NeedleTransform.rotation = Quaternion.Euler(0, 0, (fuel * -0.75f) + 90.0f);//moves the needle to show fuel decreasing when used
        FuelText.text = "Fuel remaining: " + ((fuel/240.0f)*100.0f).ToString()+"%";// used on Win Screen
    }
    /*private void Update() // old (I was massively overcomplicating it) - kept for the record
    {
        NeedleTransform.rotation = Quaternion.Euler(0, 0, (fuel*-0.75f)+90.0f);
        FuelText.text = "Fuel: "+fuel.ToString();
        if (IsRacing == true) 
        {
            DrainFuel();
        }
    }
    private IEnumerator DrainFuel() 
    {
        yield return new WaitForSeconds(1.0f);
        fuel = fuel - 20.0f;//rate of drain increased for testing purposes
    }*/
    public void DataLoad(SaveData data) 
    {
        this.fuel = data.FuelAmount;
    }
    public void DataSave(ref SaveData data) 
    { 
        data.FuelAmount = this.fuel;
    }
    
    private void refillFuel() 
    {
        fuel = 240.0f;
    }

    public void RefillButton() 
    { 
        refillFuel();
    }
    public void SaveOnButtonPress() 
    { 
        SaveManager.instance.SaveToFile();
    }
}
