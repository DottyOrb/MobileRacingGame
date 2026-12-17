using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerCar : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 8;
    [SerializeField] private float turnSpeed = 16;
    private float rightTurn;
    private Vector3 direction;
    public TMP_Text speedo;
    public Transform orientation;
    private CharacterController controller;
    public float MoveSpeed { get { return moveSpeed; } set { moveSpeed = value; } }


    void Start()
    {
        controller = GetComponent<CharacterController>();
        speedo.text = moveSpeed.ToString();
    }


    void FixedUpdate() 
    {
        PlayerMovement();
    }

    void PlayerMovement() 
    {
        turnSpeed = 128 / moveSpeed;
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
        moveSpeed = moveSpeed/2;
        Debug.Log("brake1");
    }
    public void noBrake() 
    {
        moveSpeed = moveSpeed*2;
        Debug.Log("brake2");
    }
}
