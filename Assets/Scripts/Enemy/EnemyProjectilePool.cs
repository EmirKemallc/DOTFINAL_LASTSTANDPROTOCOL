using UnityEngine;
using System.Collections.Generic;

public class EnemyProjectilePool : MonoBehaviour
{
    public static EnemyProjectilePool Instance;

    [SerializeField] private EnemyProjectile prefab;
    [SerializeField] private int poolSize = 20;

    private Queue<EnemyProjectile> _pool = new Queue<EnemyProjectile>();

    private void Awake()
    {
        Instance = this;

        for (int i = 0; i < poolSize; i++)
        {
            EnemyProjectile p = Instantiate(prefab);
            p.gameObject.SetActive(false);
            _pool.Enqueue(p);
        }
    }

    public EnemyProjectile GetFromPool(Vector3 position, Vector3 direction)
    {
        EnemyProjectile p;

        if (_pool.Count > 0)
            p = _pool.Dequeue();
        else
            p = Instantiate(prefab);

        p.transform.position = position;
        p.gameObject.SetActive(true);
        p.Init(direction);
        return p;
    }

    public void ReturnToPool(EnemyProjectile p)
    {
        p.gameObject.SetActive(false);
        _pool.Enqueue(p);
    }
}