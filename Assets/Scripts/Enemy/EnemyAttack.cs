using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [SerializeField] private float damage = 10f;
    [SerializeField] private float attackCooldown = 1f;

    private float _lastAttackTime;

    private void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (Time.time < _lastAttackTime + attackCooldown) return;

        _lastAttackTime = Time.time;
        other.GetComponent<PlayerHealth>()?.TakeDamage(damage);
    }
}