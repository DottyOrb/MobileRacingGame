using UnityEngine;

public class Grass : MonoBehaviour
{
    public PlayerCar car;
    private float moveSpeed;
    private void Start()
    {
        //car = GetComponent<PlayerCar>();
        //moveSpeed = car.MoveSpeed;
        //need to fix - should slow player when on grass and return speed to normal when off grass
    }
    private void OnTriggerEnter(Collider other)
    {
        car.MoveSpeed = car.MoveSpeed/4;
    }
    private void OnTriggerExit(Collider other)
    {
        car.MoveSpeed = car.MoveSpeed*4;
    }
}
