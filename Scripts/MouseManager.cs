using UnityEngine;

public class Click : MonoBehaviour
{
    [SerializeField] Generator generator;
    [SerializeField] House house;
    [SerializeField] GameObject LinePrefab;
    LineController lineController;

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && GameManager.gameRunning)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                
                GameObject clickedObject = hit.collider.gameObject;

                if (clickedObject != null)
                {
                    if (clickedObject.CompareTag("House"))
                    {
                        house = clickedObject.GetComponent<House>();
                    }
                    else if (clickedObject.CompareTag("Generator"))
                    {
                        if (generator == null)
                        {
                            generator = clickedObject.GetComponent<Generator>();
                            lineController = Instantiate(LinePrefab, generator.transform.position, Quaternion.identity).GetComponent<LineController>();
                            lineController.generator = generator;
                        }
                    }
                    else
                    {
                        house = null;
                        generator = null;
                        if (lineController != null)
                            Destroy(lineController.gameObject);
                    }

                    // Connect house to generator if both are selected
                    if (house != null && generator != null && !generator.IsHouseConnected(house))
                    {
                        if (house.connectedGenerator != null)
                        {
                            house.connectedGenerator.DisconnectHouse(house);
                            house.DestroyLine();
                        }


                        if (lineController.Connect(generator, house))
                        {
                            if(AudioManager.Instance != null)AudioManager.Instance.PlaySFX("Connect");
                            generator.ConnectHouse(house);
                            house.connectedGenerator = generator;
                            house.lineController = lineController;
                        }
                        else
                        {
                            // Connection failed due to cable limit
                            Destroy(lineController.gameObject);
                        }
                        ;

                        house = null;
                        generator = null;
                        lineController = null;
                    }

                    // Disconnect house from generator if both are selected and already connected
                    else if (house != null && generator != null && generator.IsHouseConnected(house))
                    {
                        generator.DisconnectHouse(house);
                        Destroy(lineController.gameObject);
                        house.DestroyLine();
                        house = null;
                        generator = null;
                    }
                }
                else
                {
                    house = null;
                    generator = null;
                    if (lineController != null)
                        Destroy(lineController.gameObject);
                }
            }
        }

        if (Input.GetMouseButtonDown(1) && GameManager.gameRunning)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                GameObject clickedObject = hit.collider.gameObject;

                if (clickedObject != null)
                {
                    if (clickedObject.CompareTag("House"))
                    {
                        house = clickedObject.GetComponent<House>();
                        house.connectedGenerator.DisconnectHouse(house);
                        house.DestroyLine();
                        house = null;
                    }
                }
                if (lineController != null && house == null)
                {
                    generator = null;
                    Destroy(lineController.gameObject);
                }
            }

        }
    }
}
