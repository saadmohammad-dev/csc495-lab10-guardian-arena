using UnityEngine;
using UnityEngine.InputSystem;
 
public class PlayerMeleeAttack : MonoBehaviour
{
    public int damage = 20;
    public float attackRange = 2.2f;
    public float attackCooldown = 0.65f;
    public float minimumFacingDot = 0f;
 
    private float nextAttackTime;
 
    private void Update()
    {
        if (CombatGameManager.Instance != null &&
            CombatGameManager.Instance.IsGameOver) return;
 
        Keyboard kb = Keyboard.current;
        if (kb == null || !kb.fKey.wasPressedThisFrame ||
            Time.time < nextAttackTime) return;
 
        nextAttackTime = Time.time + attackCooldown;
 
        Vector3 attackCenter = transform.position + Vector3.up;
        Collider[] hits = Physics.OverlapSphere(
            attackCenter, attackRange, ~0, QueryTriggerInteraction.Ignore);
 
        foreach (Collider hit in hits)
        {
            EnemyHealth enemy = hit.GetComponentInParent<EnemyHealth>();
            if (enemy == null || enemy.IsDead) continue;
 
            Vector3 toEnemy = enemy.transform.position - transform.position;
            toEnemy.y = 0f;
 
            if (toEnemy.sqrMagnitude > 0.001f &&
                Vector3.Dot(transform.forward, toEnemy.normalized) < minimumFacingDot)
                continue;
 
            enemy.TakeDamage(damage);
            return; // One target per key press.
        }
 
        if (CombatGameManager.Instance != null)
            CombatGameManager.Instance.ShowStatus("Attack missed - get closer and face the enemy.");
    }
 
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position + Vector3.up, attackRange);
    }
}

