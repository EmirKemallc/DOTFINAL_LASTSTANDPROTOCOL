using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private TextMeshProUGUI ammoText;
    [SerializeField] private TextMeshProUGUI waveText;
    [SerializeField] private GameObject helpPanel;


    private PlayerHealth _playerHealth;
    private GunShoot _gunShoot;
    private WaveManager _waveManager;

    private void Awake()
    {
        _playerHealth = FindObjectOfType<PlayerHealth>();
        _gunShoot = FindObjectOfType<GunShoot>();
        _waveManager = FindObjectOfType<WaveManager>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
            helpPanel.SetActive(!helpPanel.activeSelf);
        healthText.text = "Health: " + _playerHealth.CurrentHealth + " / " + _playerHealth.MaxHealth;
        ammoText.text = _gunShoot.CurrentAmmo + " / " + _gunShoot.TotalAmmo;
        waveText.text = "Wave: " + _waveManager.CurrentWave;
    }
}