using UnityEngine;

public enum UpgradeType
{
    GunDamage,
    SwordDamage,
    MagazineSize,
    MoveSpeed,
    DashCooldown,
    MaxHealth,
    KickForce,
    KillHeal,
    KillAmmo,
    ExtraDash,
    Armor,
    Berserk,
    HealthPotion,
    PowerBoost
}

[CreateAssetMenu(fileName = "UpgradeData", menuName = "Game/Upgrade Data")]
public class UpgradeData : ScriptableObject
{
    public string upgradeName;
    public string description;
    public UpgradeType upgradeType;
    public float value;
    public bool isRare;
    public int maxLevel = 3;
}