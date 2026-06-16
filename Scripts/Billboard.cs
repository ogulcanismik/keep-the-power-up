using UnityEngine;

public class Billboard : MonoBehaviour
{
    public Camera mainCamera;

    void Start()
    {
        if (mainCamera == null) mainCamera = Camera.main;
    }

    void LateUpdate()
    {
        // This ensures the UI faces the same direction as the camera
        // (which looks flat and clean, preventing perspective distortion)
        transform.forward = mainCamera.transform.forward;

        // ALTERNATIVE: Use this if you want it to look EXACTLY at the camera lens
        // (can cause distortion at screen edges)
        // transform.LookAt(transform.position + mainCamera.transform.rotation * Vector3.forward, mainCamera.transform.rotation * Vector3.up);
    }
}
