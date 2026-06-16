using UnityEngine;
using UnityEngine.UI;

public class Card : MonoBehaviour
{

    public Button button;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        button.onClick.AddListener(Selected);
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Selected()
    {
        CardManager cardManager = FindFirstObjectByType<CardManager>();
        cardManager.SelectCard(this.gameObject);
    }
}
