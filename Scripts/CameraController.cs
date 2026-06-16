using UnityEngine;

public class CameraController : MonoBehaviour
{
    Vector3 currentEulerAngles;
    public Transform pivotPoint;
    public float rotationSpeed = 8f;

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKey(KeyCode.Q))
            currentEulerAngles += new Vector3(0, 20, 0) * Time.deltaTime * rotationSpeed;
        else if(Input.GetKey(KeyCode.E))
            currentEulerAngles += new Vector3(0, -20, 0) * Time.deltaTime * rotationSpeed;

        pivotPoint.localEulerAngles = currentEulerAngles;
    }
}
