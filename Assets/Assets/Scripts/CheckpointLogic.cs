using UnityEngine;
using UnityEngine.Rendering;

public class CheckpointLogic : MonoBehaviour
{
    [SerializeField] private bool isFinish;
    public int CheckpointsPassed;
    private GameObject[] CheckpointObject;
    public GameObject WinScreen;
    private LevelEnd levelEnd;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        WinScreen.SetActive(false);
        CheckpointsPassed = 0;
        CheckpointObject = GameObject.FindGameObjectsWithTag("Checkpoint");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("checkpoint");
        CheckpointsPassed++;
        if (CheckpointsPassed > 2)
        {
            WinScreen.SetActive(true);
            levelEnd.ShowScore();
        }
    }
}
