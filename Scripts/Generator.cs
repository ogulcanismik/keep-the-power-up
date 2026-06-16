using System;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class Generator : MonoBehaviour
{
    //[SerializeField] TextMeshProUGUI powerText;
    [SerializeField] GameObject prefab;
    TextMeshProUGUI powerText;
    

    public static int powerCapacity = 6;

    List<House> connectedBuildings = new List<House>();

    void Start()
    {
        powerText = GetComponentInChildren<TextMeshProUGUI>();
        
        /*for (int i = 0; i < powerCapacity; i++)
        {
            {
                Debug.Log("Generating power icon " + i);
                GameObject image = Instantiate(prefab, canvas);
                image.transform.localPosition = new Vector3(i * 60 / powerCapacity, Mathf.Ceil(i / 4) * 50 / powerCapacity, 0);

            }
        }*/
    }

    void Update()
    {
        powerText.text = connectedBuildings.Count + " / " + powerCapacity;


        if (connectedBuildings.Count > 0)
        {
            for(int i = 0; i < connectedBuildings.Count; i++)
            {
                House house = connectedBuildings[i];
                if (house.isPowered == false)
                    house.isPowered = true;

                if (connectedBuildings.Count > powerCapacity)
                {
                    DisconnectAllHouses();
                }
            }
        }
    }

    public void ConnectHouse(House house)
    {
        connectedBuildings.Add(house);
    }

    public void DisconnectHouse(House house)
    {
        connectedBuildings.Remove(house);
        house.isPowered = false;
    }

    public void DisconnectAllHouses()
    {
        for (int i = 0; i < connectedBuildings.Count; i++)
        {
            connectedBuildings[i].isPowered = false;
            connectedBuildings[i].DestroyLine();
        }
        connectedBuildings.Clear();
    }

    public bool IsHouseConnected(House house)
    {
        return connectedBuildings.Contains(house);
    }


}
