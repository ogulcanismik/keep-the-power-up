using TMPro;
using UnityEngine;

public class LineController : MonoBehaviour
{
    LineRenderer lineRenderer;
    public Transform canvas;
    public Generator generator;
    public House house;
    float cableCost;
    public bool isConnected = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        canvas = GameObject.Find("CostCanvas").transform;
    }

    // Update is called once per frame
    void Update()
    {
        if (!isConnected)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                lineRenderer.SetPosition(0, generator.transform.position + Vector3.up * 2);
                lineRenderer.SetPosition(1, hit.point);

                cableCost = Vector3.Distance(generator.transform.position, hit.point) / 50f;
                cableCost = Mathf.Floor(cableCost);
                cableCost++;

                GameManager.Instance.costText.text = cableCost.ToString();

                canvas.position = hit.point + Vector3.up * 2;
            }
        }

    }

    void OnDestroy()
    {
        if (isConnected)
            GameManager.Instance.DecreaseUsedCables(Vector3.Distance(generator.transform.position, house.transform.position));
            GameManager.Instance.costText.text = "";
    }

    public bool Connect(Generator generator, House house)
    {
        this.generator = generator;
        this.house = house;
        if (GameManager.Instance.IncreaseUsedCables(Vector3.Distance(generator.transform.position, house.transform.position)))
        {
            lineRenderer.SetPosition(0, generator.transform.position + Vector3.up * 2);
            lineRenderer.SetPosition(1, house.transform.position + Vector3.up * 2);
            isConnected = true;
            GameManager.Instance.costText.text = "";
            return true;
        }
        else
        {
            isConnected = false;
            return false;
        }
        ;
    }
    
}
