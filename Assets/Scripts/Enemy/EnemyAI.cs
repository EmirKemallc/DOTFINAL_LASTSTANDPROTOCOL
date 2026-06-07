using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    [Header("Hareket")]
    [SerializeField] private float moveSpeed = 3.5f;
    [SerializeField] private float stoppingDistance = 1.5f;

    private NavMeshAgent _agent;
    private Transform _player;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip spawnSound;

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _agent.speed = moveSpeed;
        _agent.stoppingDistance = stoppingDistance;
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
        _agent.SetDestination(_player.position);
    }
}