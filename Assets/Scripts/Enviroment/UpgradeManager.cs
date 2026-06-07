using UnityEngine;
using System.Collections.Generic;

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance;

    [SerializeField] private List<UpgradeData> allUpgrades;

    private Dictionary<UpgradeType, int> _upgradeLevels = new Dictionary<UpgradeType, int>();
    private HashSet<UpgradeType> _acquiredRares = new HashSet<UpgradeType>();

    private PlayerMovement _movement;
    private PlayerHealth _health;
    private GunShoot _gun;
    private SwordSwing _sword;
    private KickAttack _kick;
    private DashMovement _dash;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        _movement = FindObjectOfType<PlayerMovement>();
        _health = FindObjectOfType<PlayerHealth>();
        _gun = FindObjectOfType<GunShoot>();
        _sword = FindObjectOfType<SwordSwing>();
        _kick = FindObjectOfType<KickAttack>();
        _dash = FindObjectOfType<DashMovement>();
    }

    public List<UpgradeData> GetRandomUpgrades(int count = 3)
    {
        List<UpgradeData> available = new List<UpgradeData>();

        foreach (UpgradeData upgrade in allUpgrades)
        {
            if (upgrade.upgradeType == UpgradeType.HealthPotion ||
                upgrade.upgradeType == UpgradeType.PowerBoost)
                continue;

            if (upgrade.isRare)
            {
                if (!_acquiredRares.Contains(upgrade.upgradeType))
                    available.Add(upgrade);
            }
            else
            {
                int level = GetLevel(upgrade.upgradeType);
                if (level < upgrade.maxLevel)
                    available.Add(upgrade);
            }
        }

        if (available.Count == 0)
            return GetInfiniteUpgrades();

        List<UpgradeData> result = new List<UpgradeData>();
        while (result.Count < count && available.Count > 0)
        {
            int index = Random.Range(0, available.Count);
            result.Add(available[index]);
            available.RemoveAt(index);
        }

        return result;
    }
    private List<UpgradeData> GetInfiniteUpgrades()
    {
        List<UpgradeData> infinite = new List<UpgradeData>();
        foreach (UpgradeData upgrade in allUpgrades)
        {
            if (upgrade.upgradeType == UpgradeType.HealthPotion ||
                upgrade.upgradeType == UpgradeType.PowerBoost)
                infinite.Add(upgrade);
        }
        return infinite;
    }

    public void ApplyUpgrade(UpgradeData upgrade)
    {
        if (upgrade.isRare)
            _acquiredRares.Add(upgrade.upgradeType);
        else
            IncrementLevel(upgrade.upgradeType);

        switch (upgrade.upgradeType)
        {
            case UpgradeType.GunDamage:
                _gun.AddDamage(upgrade.value);
                break;
            case UpgradeType.SwordDamage:
                _sword.AddDamage(upgrade.value);
                break;
            case UpgradeType.MagazineSize:
                _gun.UpgradeMagazineSize((int)upgrade.value);
                break;
            case UpgradeType.MoveSpeed:
                _movement.AddSpeed(upgrade.value);
                break;
            case UpgradeType.DashCooldown:
                _dash.ReduceCooldown(upgrade.value);
                break;
            case UpgradeType.MaxHealth:
                _health.AddMaxHealth(upgrade.value);
                break;
            case UpgradeType.KickForce:
                _kick.AddKickForce(upgrade.value);
                break;
            case UpgradeType.KillHeal:
                _health.SetKillHeal(true, upgrade.value);
                break;
            case UpgradeType.KillAmmo:
                _gun.SetKillAmmo(true, (int)upgrade.value);
                break;
            case UpgradeType.ExtraDash:
                _dash.AddExtraDash();
                break;
            case UpgradeType.Armor:
                _health.SetArmor(upgrade.value);
                break;
            case UpgradeType.Berserk:
                _sword.SetBerserk(true);
                break;
            case UpgradeType.HealthPotion:
                _health.HealInstant(upgrade.value);
                break;
            case UpgradeType.PowerBoost:
                _gun.AddDamage(upgrade.value);
                _sword.AddDamage(upgrade.value);
                break;
        }
    }
    public bool IsInfiniteMode()
    {
        foreach (UpgradeData upgrade in allUpgrades)
        {
            if (upgrade.upgradeType == UpgradeType.HealthPotion ||
                upgrade.upgradeType == UpgradeType.PowerBoost)
                continue;

            if (upgrade.isRare)
            {
                if (!_acquiredRares.Contains(upgrade.upgradeType))
                    return false;
            }
            else
            {
                if (GetLevel(upgrade.upgradeType) < upgrade.maxLevel)
                    return false;
            }
        }
        return true;
    }

    private int GetLevel(UpgradeType type)
    {
        return _upgradeLevels.ContainsKey(type) ? _upgradeLevels[type] : 0;
    }

    private void IncrementLevel(UpgradeType type)
    {
        if (!_upgradeLevels.ContainsKey(type))
            _upgradeLevels[type] = 0;
        _upgradeLevels[type]++;
    }
}