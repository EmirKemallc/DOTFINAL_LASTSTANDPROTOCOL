using System;
using UnityEngine;
using System.Collections;
using Random = UnityEngine.Random;

public class PlayerHealth : MonoBehaviour
{
    [Header("Can")]
    [SerializeField] private float maxHealth = 100f;

    [Header("Kamera Titremesi")]
    [SerializeField] private float shakeDuration = 0.2f;
    [SerializeField] private float shakeMagnitude = 0.1f;
    
    [Header("Ses")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip hurtSound;

    private float _currentHealth;
    private Camera _cam;
    private Vector3 _originalCamPos;

    public float CurrentHealth => _currentHealth;
    public float MaxHealth => maxHealth;
    private bool _killHeal;
    private float _killHealAmount;
    private float _armor;

    public void AddMaxHealth(float amount)
    {
        maxHealth += amount;
        _currentHealth += amount;
    }

    public void SetKillHeal(bool active, float amount)
    {
        _killHeal = active;
        _killHealAmount = amount;
    }

    public void SetArmor(float amount) => _armor = amount;

    public void OnEnemyKilled()
    {
        if (_killHeal)
            _currentHealth = Mathf.Min(_currentHealth + _killHealAmount, maxHealth);
    }

    private void Update()
    {
        if (transform.position.y < -1)
            Die();
    }

    private void Awake()
    {
        _currentHealth = maxHealth;
        _cam = Camera.main;
        _originalCamPos = _cam.transform.localPosition;
    }

    public void TakeDamage(float amount)
    {
        if (hurtSound != null)
            audioSource.PlayOneShot(hurtSound);
        amount *= (1f - _armor);
        _currentHealth -= amount;
        StartCoroutine(CameraShake());

        if (_currentHealth <= 0f)
            Die();
    }
    
    public void FullHeal()
    {
        _currentHealth = maxHealth;
    }
    public void HealInstant(float amount)
    {
        _currentHealth = Mathf.Min(_currentHealth + amount, maxHealth);
    }

    private IEnumerator CameraShake()
    {
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            Vector3 randomOffset = Random.insideUnitSphere * shakeMagnitude;
            _cam.transform.localPosition = _originalCamPos + randomOffset;
            elapsed += Time.deltaTime;
            yield return null;
        }

        _cam.transform.localPosition = _originalCamPos;
    }

    private void Die()
    {
        FindObjectOfType<MouseLook>()?.SetDead();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        GameManager.Instance?.SaveHighestWave(FindObjectOfType<WaveManager>().CurrentWave);
        GameOverUI.Instance?.ShowGameOver(GameManager.Instance.KillCount, FindObjectOfType<WaveManager>().CurrentWave, GameManager.Instance.GetHighestWave());
    }
}