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
        //verticalInput = ;
        //horizontalInput = ;
    }
    void PlayerMovement() 
    {
        direction = orientation.forward + orientation.right;
        rb.AddForce(direction.normalized * playerSpeed*10.0f, ForceMode.Force);
    }
    void LeftButton() 
    { 
        
    }
    void RightButton() 
    { 
        
    }
}
