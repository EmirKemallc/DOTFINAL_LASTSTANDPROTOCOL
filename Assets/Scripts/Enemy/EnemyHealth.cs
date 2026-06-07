using UnityEngine;
using UnityEngine.AI;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private EnemyData enemyData;
    [Header("Ses")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip hitSound;
    
    private float _maxHealth;
    private float _currentHealth;
    private NavMeshAgent _agent;
    private Renderer _renderer;
    private Color _originalColor;
    
    public float CurrentHealth => _currentHealth;
    public float MaxHealth => _maxHealth;
    public bool IsKicked { get; set; } = false;

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _renderer = GetComponentInChildren<Renderer>();
        _originalColor = _renderer.material.color;

        if (enemyData != null)
        {
            _maxHealth = enemyData.maxHealth;
            _agent.speed = enemyData.moveSpeed;
        }

        _currentHealth = _maxHealth;
    }

    public void SetStats(float health, float speed)
    {
        _maxHealth = health;
        _currentHealth = health;
        _agent.speed = speed;
    }

    public void TakeDamage(float amount)
    {
        if (hitSound != null)
            audioSource.PlayOneShot(hitSound);
        _currentHealth -= amount;
        StartCoroutine(HitFlash());

        if (_currentHealth <= 0f)
            Die();
    }

    public void Stun(float duration)
    {
        StartCoroutine(StunRoutine(duration));
    }

    private System.Collections.IEnumerator HitFlash()
    {
        _renderer.material.color = Color.red;
        yield return new WaitForSeconds(0.2f);
        _renderer.material.color = _originalColor;
    }

    private System.Collections.IEnumerator StunRoutine(float duration)
    {
        _agent.isStopped = true;
        yield return new WaitForSeconds(duration);
        _agent.isStopped = false;
    }

    private void Die()
    {
        UpgradeManager upgradeManager = FindObjectOfType<UpgradeManager>();
        if (upgradeManager != null)
        {
            FindObjectOfType<PlayerHealth>()?.OnEnemyKilled();
            FindObjectOfType<GunShoot>()?.OnEnemyKilled();
        }

        WaveManager waveManager = FindObjectOfType<WaveManager>();
        if (waveManager != null)
            waveManager.OnEnemyDied();
        GameManager.Instance?.AddKill();
        Destroy(gameObject);
    }
}