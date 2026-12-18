using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class PlayerCar : MonoBehaviour, ISaveData
{
    [SerializeField] private float moveSpeed = 8;
    [SerializeField] private float turnSpeed = 16;
    private float rightTurn;
    private Vector3 direction;
    public TMP_Text speedo;
    public Transform orientation;
    
    private SpriteRenderer spriteRenderer;
    private CharacterController controller;
    public float MoveSpeed { get { return moveSpeed; } set { moveSpeed = value; } }

    //sprites
    private int carColour;
    public Sprite BlueN;
    public Sprite BlueB;
    public Sprite GreenN;
    public Sprite GreenB;
    public Sprite OrangeN;
    public Sprite OrangeB;
    public Sprite PurpleN;
    public Sprite PurpleB;
    private bool isBraking;


    void Start()
    {
        controller = GetComponent<CharacterController>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        speedo.text = moveSpeed.ToString();
        SwapSprites();
    }

    public void DataLoad(SaveData data) 
    {
        this.carColour = data.CarColour;
    }
    public void DataSave(ref SaveData data) 
    { 
        
    }

    void FixedUpdate() 
    {
        PlayerMovement();
    }

    private void SwapSprites() 
    {
        if (isBraking)
        {
            if (carColour == 1) 
            {
                spriteRenderer.sprite = GreenB;
            }
            if (carColour == 2) 
            {
                spriteRenderer.sprite = OrangeB;
            }
            if (carColour == 3) 
            { 
                spriteRenderer.sprite = PurpleB;
            }
            else
            {
                spriteRenderer.sprite = BlueB;
            }
        }
        else 
        {
            if (carColour == 1)
            {
                spriteRenderer.sprite = GreenN;
            }
            if (carColour == 2)
            {
                spriteRenderer.sprite = OrangeN;
            }
            if (carColour == 3)
            {
                spriteRenderer.sprite = PurpleN;
            }
            else
            {
                spriteRenderer.sprite = BlueN;
            }
        }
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
        isBraking = true;
        moveSpeed = moveSpeed/2;
        SwapSprites();
    }
    public void noBrake() 
    {
        isBraking = false;
        moveSpeed = moveSpeed*2;
        SwapSprites();
    }
}
