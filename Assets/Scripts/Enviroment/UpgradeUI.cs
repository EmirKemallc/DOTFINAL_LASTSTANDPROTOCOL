using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class UpgradeUI : MonoBehaviour
{
    public static UpgradeUI Instance;

    [SerializeField] private GameObject upgradePanel;
    [SerializeField] private Button[] upgradeButtons;
    [SerializeField] private TextMeshProUGUI[] upgradeNames;
    [SerializeField] private TextMeshProUGUI[] upgradeDescs;
    [SerializeField] private TextMeshProUGUI titleText;

    private List<UpgradeData> _currentUpgrades;

    private void Awake()
    {
        Instance = this;
        upgradePanel.SetActive(false);
    }

    public void ShowUpgrades()
    {
        _currentUpgrades = UpgradeManager.Instance.GetRandomUpgrades(3);
        bool isInfinite = UpgradeManager.Instance.IsInfiniteMode();
        titleText.text = isInfinite ? "Sınırsız Upgrade" : "Upgrade Seç";
        
        for (int i = 0; i < upgradeButtons.Length; i++)
        {
            if (i < _currentUpgrades.Count)
            {
                upgradeNames[i].text = _currentUpgrades[i].upgradeName;
                upgradeDescs[i].text = _currentUpgrades[i].description;
                
                int index = i;
                upgradeButtons[i].onClick.RemoveAllListeners();
                upgradeButtons[i].onClick.AddListener(() => SelectUpgrade(index));
                upgradeButtons[i].gameObject.SetActive(true);
            }
            else
            {
                upgradeButtons[i].gameObject.SetActive(false);
            }
        }

        upgradePanel.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void SelectUpgrade(int index)
    {
        UpgradeManager.Instance.ApplyUpgrade(_currentUpgrades[index]);
        upgradePanel.SetActive(false);
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        WaveManager.Instance.StartNextWaveFromUpgrade();
    }
}