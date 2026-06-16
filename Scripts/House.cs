using System;
using UnityEngine;

public class House : MonoBehaviour
{
    public Generator connectedGenerator;
    public LineController lineController;
    [SerializeField] public bool isPowered = false;

    private float waitDuration = 3f;
    private float lastPoweredTime;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lastPoweredTime = Time.time;
    }

    // Update is called once per frame
    void Update()
    {
        if (isPowered)
        {
            lastPoweredTime = Time.time;
            transform.GetChild(1).gameObject.SetActive(true);
        }
        else
        {
            transform.GetChild(1).gameObject.SetActive(false);

            if (Time.time > lastPoweredTime + waitDuration)
                GameManager.Instance.DecreaseHappiness(1 * Time.deltaTime);

        }
    }

    public void DestroyLine(){
        if (lineController != null)
        {
            Destroy(lineController.gameObject);
            lineController = null;
        }
    }
}
