using System;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public static bool gameRunning = true;

    public GameObject gameOverUI;
    public GameObject happinessUIPivot;
    public GameObject happinessUILight;
    public TextMeshProUGUI cablesText;
    public TextMeshProUGUI costText;
    public CardManager cardManager;
    [SerializeField] float happiness = 20f;
    [SerializeField] float usedCables = 0f;
    public float maxHappiness = 100f;
    public float maxCables = 36f;

    float regenRate = 10f;
    float waitDuration = 3f;

    private float lastDecreaseTime;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(Instance.gameObject); Instance = this;};
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 0.2f;
    }

    // Update is called once per frame
    void Update()
    {
        if(!gameRunning) return;
        cablesText.text = Mathf.FloorToInt(maxCables - usedCables).ToString();

        if (Time.time > lastDecreaseTime + waitDuration)
        {
            RegenerateHappiness();
        }
        if (happiness <= 0)
        {
            gameOverUI.SetActive(true);
            Time.timeScale = 0f;
        }
        UpdateHappinessUI();
    }

    public void DecreaseHappiness(float amount)
    {
        if(!gameRunning) return;
        happiness -= amount;
        lastDecreaseTime = Time.time;
    }

    private void RegenerateHappiness()
    {
        if (!gameRunning) return;
        if (happiness >= maxHappiness)
        {
            happiness = maxHappiness;
            return;
        }

        happiness += regenRate * Time.deltaTime;
    }

    private void UpdateHappinessUI()
    {
        if (!gameRunning) return;
        var rotation = happinessUIPivot.transform.localRotation;
        happinessUIPivot.transform.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(-12, 12, happiness / maxHappiness));

        var lightColor = Color.Lerp(Color.red, Color.green, happiness / maxHappiness);
        happinessUILight.GetComponent<Light>().color = lightColor;
       
    }

    public bool IncreaseUsedCables(float amount)
    {
        Debug.Log(amount.ToString());
        float cableAmount = amount / 50f;
        cableAmount = Mathf.Floor(cableAmount);
        cableAmount++;
        if (usedCables + cableAmount <= maxCables)
        {
            usedCables += cableAmount;
            return true;
        }
        return false;
    }

    public void DecreaseUsedCables(float amount)
    {
        Debug.Log(amount.ToString());
        float cableAmount = amount / 50f;
        cableAmount = Mathf.Floor(cableAmount);
        cableAmount++;
        usedCables -= cableAmount;
    }

    public void UpdateCostText(string text)
    {
        costText.text = text;
    }

    public void ProposeCard(){
        PauseGame();
        cardManager.ProposeCard();
    }

    public void IncreaseMaxCables(float amount)
    {
        maxCables += amount;
    }

    public void PauseGame()
    {
        Time.timeScale = 0f;
        gameRunning = false;
    }

    public void ResumeGame()
    {
        Time.timeScale = 0.2f;
        gameRunning = true;
    }

    public void RestartGame()
    {
        Debug.Log("Restarting Game");
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

}
