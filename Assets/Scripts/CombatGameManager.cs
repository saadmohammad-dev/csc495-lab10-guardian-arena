using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
 
public class CombatGameManager : MonoBehaviour
{
    public static CombatGameManager Instance { get; private set; }
    public bool IsGameOver { get; private set; }
 
    [Header("Gameplay References")]
    public PlayerHealth playerHealth;
    public EnemyHealth enemyHealth;
    public EnemyCombatAI enemyAI;
 
    [Header("HUD References")]
    public Slider playerHealthBar;
    public Slider enemyHealthBar;
    public TMP_Text playerHealthText;
    public TMP_Text enemyHealthText;
    public TMP_Text enemyStateText;
    public TMP_Text statusText;
 
    [Header("End Panel")]
    public GameObject resultPanel;
    public TMP_Text resultText;
 
    private float clearStatusAt;
 
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
 
        Instance = this;
        Time.timeScale = 1f;
        if (resultPanel != null) resultPanel.SetActive(false);
    }
 
    private void Start()
    {
        if (playerHealthBar != null && playerHealth != null)
            playerHealthBar.maxValue = playerHealth.maxHealth;
 
        if (enemyHealthBar != null && enemyHealth != null)
            enemyHealthBar.maxValue = enemyHealth.maxHealth;
 
        RefreshHUD();
    }
 
    private void Update()
    {
        RefreshHUD();
 
        if (!IsGameOver && statusText != null &&
            Time.time >= clearStatusAt)
            statusText.text = "WASD: Move | Shift: Run | Space: Jump | F: Attack";
    }
 
    private void RefreshHUD()
    {
        if (playerHealth != null)
        {
            if (playerHealthBar != null)
                playerHealthBar.value = playerHealth.CurrentHealth;
            if (playerHealthText != null)
                playerHealthText.text = "Player HP: " + playerHealth.CurrentHealth;
        }
 
        if (enemyHealth != null)
        {
            if (enemyHealthBar != null)
                enemyHealthBar.value = enemyHealth.CurrentHealth;
            if (enemyHealthText != null)
                enemyHealthText.text = "Enemy HP: " + enemyHealth.CurrentHealth;
        }
 
        if (enemyStateText != null && enemyAI != null)
            enemyStateText.text = "Enemy State: " + enemyAI.CurrentState;
    }
 
    public void ShowStatus(string message)
    {
        if (statusText == null || IsGameOver) return;
        statusText.text = message;
        clearStatusAt = Time.time + 1.4f;
    }
 
    public void EndGame(bool playerWon)
    {
        if (IsGameOver) return;
 
        IsGameOver = true;
        RefreshHUD();
 
        if (resultPanel != null) resultPanel.SetActive(true);
        if (resultText != null)
            resultText.text = playerWon ? "VICTORY! Guardian defeated." :
                                          "GAME OVER! The Guardian won.";
 
        Time.timeScale = 0f;
    }
 
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
 
    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
