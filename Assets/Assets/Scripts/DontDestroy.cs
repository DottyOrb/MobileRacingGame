using Unity.VisualScripting;
using UnityEngine;

public class DontDestroy : MonoBehaviour
{
    void Awake()
    {
        GameObject[] objs = GameObject.FindGameObjectsWithTag("SavingManager");
        if (objs.Length > 1) 
        {
            Destroy(this.gameObject);
        }
        DontDestroyOnLoad(this.gameObject);
        //https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/object/dontdestroyonload adapted from here
    }
}
