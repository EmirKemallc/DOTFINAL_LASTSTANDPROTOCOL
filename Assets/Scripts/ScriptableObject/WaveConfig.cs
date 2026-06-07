using UnityEngine;

[CreateAssetMenu(fileName = "WaveConfig", menuName = "Game/Wave Config")]
public class WaveConfig : ScriptableObject
{
    public EnemyData meleeData;
    public EnemyData rangedData;
    public EnemyData bossData;

    public float timeBetweenWaves = 5f;
    public float spawnDelay = 0.8f;

    public int powerUpStartWave = 10;
    public int powerUpInterval = 5;
    public float healthIncreasePerPowerUp = 30f;
    public float speedIncreasePerPowerUp = 0.3f;
}