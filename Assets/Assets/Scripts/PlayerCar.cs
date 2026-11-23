using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerCar : MonoBehaviour
{
    [SerializeField] private float playerSpeed;
    private Vector3 direction;
    private Rigidbody rb;
    public Transform orientation;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate() 
    {
        PlayerMovement();
    }
    void playerinput() 
    {

    }
    void PlayerMovement() 
    {
        rb.linearVelocity = transform.forward*playerSpeed;
    }
    void LeftButton() 
    { 
        
    }
    void RightButton() 
    { 
        
    }
}
