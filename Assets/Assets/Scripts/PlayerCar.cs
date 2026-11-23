using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerCar : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    [SerializeField] private float turnSpeed;
    public float rightTurn;
    private Vector3 direction;
    
    //private Rigidbody rb;
    public Transform orientation;
    private CharacterController controller;
    bool onGrass;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //rb = GetComponent<Rigidbody>();
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (onGrass)
        { moveSpeed = 2; }
        else if (!onGrass)
        { moveSpeed = 6; }
    }

    void FixedUpdate() 
    {
        PlayerMovement();
    }

    void PlayerMovement() 
    {
        //rb.linearVelocity = transform.forward*moveSpeed;
        transform.Rotate(0, rightTurn * turnSpeed * Time.deltaTime, 0);
        direction = transform.forward*moveSpeed;
        controller.Move(direction * Time.deltaTime);
    }
    public void RightButton()
    {
        
        rightTurn = 1;
    }
    public void LeftButton() 
    {
        rightTurn = -1;   
    }
    public void NoButton() 
    {
        rightTurn = 0;
    }
    public void BrakePedal() 
    { 
        moveSpeed = 1;
    }
    public void noBrake() 
    {
        moveSpeed = 10;
    }
}
