using UnityEngine;
using UnityEngine.UIElements;

public class FuelGauge : MonoBehaviour
{
    private Transform NeedleTransform;
    public GameObject Needle;
    public float fuel;

    private void Start()
    {
        NeedleTransform = Needle.transform;
    }
    private void Update()
    {
        NeedleTransform.rotation = Quaternion.Euler(0, 0, (fuel*-0.75f)+90.0f);
    }

}
