using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBar : MonoBehaviour
{
    [SerializeField] private Image healthBarFill;

    private EnemyHealth _enemyHealth;
    private Transform _cam;

    private void Awake()
    {
        _enemyHealth = GetComponentInParent<EnemyHealth>();
        _cam = Camera.main.transform;
    }

    private void Update()
    {
        healthBarFill.fillAmount = _enemyHealth.CurrentHealth / _enemyHealth.MaxHealth;
        transform.LookAt(_cam);
        transform.Rotate(0, 180f, 0);
    }
}