using UnityEngine;
using UnityEngine.Rendering;

public class CheckpointLogic : MonoBehaviour
{
    [SerializeField] private bool isFinish;
    public bool activateFinish;
    private GameObject CheckpointObject;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        activateFinish = false;
        CheckpointObject = GetComponent<GameObject>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        
        if (isFinish) 
        {
            if (activateFinish) { Debug.Log("End of Level"); }
            
        }
        if (!isFinish)
        { 
            activateFinish = true;
        }
    }
}
