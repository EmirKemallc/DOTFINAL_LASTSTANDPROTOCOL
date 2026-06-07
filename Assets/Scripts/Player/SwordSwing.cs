using UnityEngine;
using System.Collections;

public class SwordSwing : MonoBehaviour
{
    [Header("Saldırı Ayarları")]
    [SerializeField] private float damage = 34f;
    [SerializeField] private float attackCooldown = 0.5f;
    [SerializeField] private float attackRange = 2f;

    [Header("Animasyon Ayarları")]
    [SerializeField] private float swingDuration = 0.15f;
    [SerializeField] private Vector3 swingRotation = new Vector3(45, -60, 30);
    
    [Header("Ses")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip swordSFX;

    private Quaternion _originalRotation;
    private bool _isAttacking;
    private float _lastAttackTime;
    private Camera _cam;
    private float _baseCooldown;    
    private bool _berserk;

    public void AddDamage(float amount) => damage += amount;
    public void SetBerserk(bool active) => _berserk = active;


    private void Awake()
    {
        _cam = Camera.main;
        _originalRotation = transform.localRotation;
        _baseCooldown = attackCooldown;
    }

    private void HandleBerserk()
    {
        PlayerHealth health = FindObjectOfType<PlayerHealth>();
        if (_berserk && health != null && health.CurrentHealth / health.MaxHealth <= 0.2f)
            attackCooldown = _baseCooldown * 0.5f;
        else
            attackCooldown = _baseCooldown;
    }

    private void Update()
    {
        HandleBerserk();
        if (Input.GetMouseButtonDown(1) && Time.time >= _lastAttackTime + attackCooldown && !_isAttacking)
        {
            StartCoroutine(SwingRoutine());
        }
    }

    private IEnumerator SwingRoutine()
    {
        _isAttacking = true;
        _lastAttackTime = Time.time;

        CheckHit();

        Quaternion startRot = _originalRotation;
        Quaternion targetRot = _originalRotation * Quaternion.Euler(swingRotation);

        float elapsed = 0;
        while (elapsed < swingDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / swingDuration;
            transform.localRotation = Quaternion.Slerp(startRot, targetRot, Mathf.Sin(t * Mathf.PI * 0.5f));
            if (swordSFX != null)
            {
                audioSource.Stop();
                audioSource.clip = swordSFX;
                audioSource.Play();
            }
            yield return null;
        }

        elapsed = 0;
        float returnDuration = swingDuration * 2f;
        while (elapsed < returnDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / returnDuration;
            transform.localRotation = Quaternion.Slerp(targetRot, startRot, t);
            yield return null;
        }

        transform.localRotation = startRot;
        _isAttacking = false;
    }

    private void CheckHit()
    {
        Vector3 origin = _cam.transform.position + _cam.transform.forward * (attackRange / 2);
        Collider[] hits = Physics.OverlapSphere(origin, attackRange / 2);

        foreach (Collider hit in hits)
        {
            EnemyHealth enemy = hit.GetComponent<EnemyHealth>();
            if (enemy != null)
                enemy.TakeDamage(damage);
        }
    }
}