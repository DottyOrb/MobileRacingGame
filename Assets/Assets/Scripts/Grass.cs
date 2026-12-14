using UnityEngine;

public class Grass : MonoBehaviour
{
    private PlayerCar car;
    private void Start()
    {
        car = GetComponent<PlayerCar>();
        //need to fix - should slow player when on grass and return speed to normal when off grass
    }
    private void OnTriggerEnter(Collider other)
    {
        car.MoveSpeed = 2.0f;
    }
    private void OnTriggerExit(Collider other)
    {
        car.MoveSpeed = 8.0f;
    }
}
