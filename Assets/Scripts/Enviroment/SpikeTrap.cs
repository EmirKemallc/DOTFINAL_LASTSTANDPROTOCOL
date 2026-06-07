using UnityEngine;

public class SpikeTrap : MonoBehaviour
{
    [SerializeField] private float damage = 50f;
    [SerializeField] private float stunDuration = 2f;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip trapDamage;

    private void OnTriggerEnter(Collider other)
    {
        CheckHit(other);
    }

    private void OnTriggerStay(Collider other)
    {
        CheckHit(other);
    }

    private void CheckHit(Collider other)
    {
        EnemyHealth enemy = other.GetComponent<EnemyHealth>();
        if (enemy == null || !enemy.IsKicked) return;
        if (trapDamage != null)
            audioSource.PlayOneShot(trapDamage);
        enemy.TakeDamage(damage);
        enemy.Stun(stunDuration);
        enemy.IsKicked = false;
    }
}