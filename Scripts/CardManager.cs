using System.Collections.Generic;
using UnityEngine;

public class CardManager : MonoBehaviour
{

    public Transform mainCanvas;
    public GameObject[] cardPrefabs;
    List<GameObject> createdCards = new List<GameObject>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void ProposeCard()
    {
        GameManager.Instance.PauseGame();
        GameObject card = SpawnCard(1);
        card.transform.position += new Vector3(-1 * Screen.width / 6, 0, 0);
        createdCards.Add(card);
        card = SpawnCard(0);
        card.transform.position += new Vector3(1 * Screen.width / 6, 0, 0);
        createdCards.Add(card);
    }

    public GameObject SpawnCard(int cardIndex)
    {
        return Instantiate(cardPrefabs[cardIndex], mainCanvas);
    }

    public void SelectCard(GameObject card)
    {
        switch (card.name)
        {
            case "MoreCableCard(Clone)":
                GameManager.Instance.maxCables += 16;
                break;
            case "MoreCapacityCard(Clone)":
                Generator.powerCapacity += 2;
                break;
            default:
                Debug.Log("Unknown card selected");
                break;
        }
        Destroy(createdCards[0]);
        Destroy(createdCards[1]);
        createdCards.Clear();
        GameManager.Instance.ResumeGame();
    }

}
