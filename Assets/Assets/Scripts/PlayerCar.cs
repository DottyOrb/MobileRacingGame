using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class PlayerCar : MonoBehaviour, ISaveData
{
    //basics and movement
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
    //end of level
    private int checkpointsPassed;
    private LevelEnd levelEnd;
    

    void Start()
    {
        controller = GetComponent<CharacterController>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        SwapSprites();
        checkpointsPassed = 0;
        levelEnd = FindFirstObjectByType<LevelEnd>();
    }

    public void DataLoad(SaveData data) 
    {
        this.carColour = data.CarColour;
    }
    public void DataSave(ref SaveData data) 
    { 
        
    }
    private void Update()
    {
        speedo.text = string.Format("{0:00}",moveSpeed);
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
            else if (carColour == 2) 
            {
                spriteRenderer.sprite = OrangeB;
            }
            else if (carColour == 3) 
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
            else if (carColour == 2)
            {
                spriteRenderer.sprite = OrangeN;
            }
            else if (carColour == 3)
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
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Checkpoint") 
        {
            Debug.Log("checkpoint");
            checkpointsPassed++;
            if (checkpointsPassed >= 3) 
            {
                levelEnd.ShowScore();
            }
        }
    }
}
