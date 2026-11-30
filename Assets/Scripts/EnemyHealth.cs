using UnityEngine;
 
public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 60;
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
        Debug.Log("Enemy health: " + CurrentHealth);
 
        if (CombatGameManager.Instance != null)
            CombatGameManager.Instance.ShowStatus("Enemy hit! -" + amount + " HP");
 
        if (IsDead)
        {
            EnemyCombatAI ai = GetComponent<EnemyCombatAI>();
            if (ai != null) ai.enabled = false;
 
            if (CombatGameManager.Instance != null)
                CombatGameManager.Instance.EndGame(true);
        }
    }
}
