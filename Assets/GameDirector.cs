using TMPro;
using UnityEngine;

public class GameDirector : MonoBehaviour
{
    [Header("遊戲時間與金錢")]
    [SerializeField] private float totalTime = 60f;
    private float remainingTime;
    private int currentMoney;
    private bool isGameOver;

    [Header("場景關聯")]
    [SerializeField] private CoinFactory coinFactory;
    [SerializeField] private SidewaysMover playerMover;

    [Header("UI 元件")]
    [SerializeField] private TMP_Text moneyText;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private GameObject gameOverObject;

    private void Awake()
    {
        remainingTime = totalTime;
        currentMoney = 0;

        if (gameOverObject != null)
        {
            gameOverObject.SetActive(false);
        }

        if (coinFactory != null)
        {
            coinFactory.SetDirector(this);
            coinFactory.SetSpawningEnabled(true);
        }

        UpdateMoneyUI();
        UpdateTimerUI();
    }

    private void Update()
    {
        if (isGameOver) return;

        remainingTime -= Time.deltaTime;
        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            UpdateTimerUI();
            EndGame();
            return;
        }

        UpdateTimerUI();
    }

    public void HandleCoinCaught(int amount, FallingCoin coin)
    {
        if (isGameOver) return;

        if (coin != null)
        {
            coin.OnCaught -= HandleCoinCaught;
        }

        currentMoney += amount;
        UpdateMoneyUI();
    }

    private void UpdateMoneyUI()
    {
        if (moneyText != null)
        {
            moneyText.text = $"Money: ${currentMoney}";
        }
    }

    private void UpdateTimerUI()
    {
        if (timerText != null)
        {
            timerText.text = $"Timer: {Mathf.CeilToInt(remainingTime)}s";
        }
    }

    private void EndGame()
    {
        isGameOver = true;

        if (coinFactory != null)
        {
            coinFactory.SetSpawningEnabled(false);
        }

        if (playerMover != null)
        {
            playerMover.enabled = false;
        }

        if (gameOverObject != null)
        {
            gameOverObject.SetActive(true);
        }

        Time.timeScale = 0f;
    }
}