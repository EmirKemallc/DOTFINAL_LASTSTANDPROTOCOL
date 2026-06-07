using UnityEngine;
using UnityEngine.AI;

public class RangedEnemy : MonoBehaviour
{
    [SerializeField] private EnemyData enemyData;
    [SerializeField] private float attackRange = 10f;
    [SerializeField] private float retreatDistance = 5f;
    [SerializeField] private Transform firePoint;
    
    [Header("Ses")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip shootSound;
    [SerializeField] private AudioClip spawnSound;

    private NavMeshAgent _agent;
    private Transform _player;
    private float _lastAttackTime;

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _agent.speed = enemyData.moveSpeed;
    }

    private void Start()
    {
        _player = GameObject.FindWithTag("Player").transform;
        if (spawnSound != null)
            audioSource.PlayOneShot(spawnSound);
    }

    private void Update()
    {
        if (_player == null) return;
        if (!_agent.isOnNavMesh) return;

        float distance = Vector3.Distance(transform.position, _player.position);

        if (distance > attackRange)
            Chase();
        else
            Shoot();
    }

    private void Shoot()
    {
        transform.LookAt(_player);

        if (Time.time < _lastAttackTime + enemyData.attackCooldown) return;

        _lastAttackTime = Time.time;
        StartCoroutine(ShootBurst());
        Reposition();
    }

    private void Reposition()
    {
        Vector3 randomDirection = Random.insideUnitSphere * 5f;
        randomDirection.y = 0f;
        Vector3 newPos = transform.position + randomDirection;

        UnityEngine.AI.NavMeshHit hit;
        if (UnityEngine.AI.NavMesh.SamplePosition(newPos, out hit, 5f, UnityEngine.AI.NavMesh.AllAreas))
            _agent.SetDestination(hit.position);
    }

    private void Chase()
    {
        _agent.SetDestination(_player.position);
    }

   
    

    private System.Collections.IEnumerator ShootBurst()
    {
        for (int i = 0; i < 3; i++)
        {
            if (shootSound != null)
                audioSource.PlayOneShot(shootSound);
            Vector3 direction = (_player.position - firePoint.position).normalized;
            EnemyProjectilePool.Instance.GetFromPool(firePoint.position, direction);
            yield return new WaitForSeconds(0.4f);
        }
    }
}