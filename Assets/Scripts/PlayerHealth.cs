using UnityEngine;
 
public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int CurrentHealth { get; private set; }
    public bool IsDead => CurrentHealth <= 0;
 
    private void Awake()
    {
        CurrentHealth = maxHealth;
    }
 
    public void TakeDamage(int amount)
    {
        if (IsDead || amount <= 0) return;
 
        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        Debug.Log("Player health: " + CurrentHealth);
 
        if (CombatGameManager.Instance != null)
            CombatGameManager.Instance.ShowStatus("Player hit! -" + amount + " HP");
 
        if (IsDead && CombatGameManager.Instance != null)
            CombatGameManager.Instance.EndGame(false);
    }
}
