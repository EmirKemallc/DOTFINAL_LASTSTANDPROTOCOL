using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private float lifetime = 5f;
    [SerializeField] private float damage = 15f;

    private Vector3 _direction;
    private float _spawnTime;

    public void Init(Vector3 direction)
    {
        _direction = direction.normalized;
        _spawnTime = Time.time;
    }

    private void Update()
    {
        transform.position += _direction * speed * Time.deltaTime;

        if (Time.time >= _spawnTime + lifetime)
            EnemyProjectilePool.Instance.ReturnToPool(this);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerHealth>()?.TakeDamage(damage);
            EnemyProjectilePool.Instance.ReturnToPool(this);
        }
    }
}