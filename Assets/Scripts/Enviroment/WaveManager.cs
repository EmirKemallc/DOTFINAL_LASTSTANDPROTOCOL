using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class WaveManager : MonoBehaviour
{
    public int CurrentWave => _currentWave;
    [SerializeField] private WaveConfig waveConfig;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private Transform bossSpawnPoint;

    private int _currentWave = 0;
    private int _aliveEnemies = 0;
    private bool _waveActive = false;

    private readonly int[] _lateWaveEnemyCounts = { 3, 5, 7, 10 };
    public static WaveManager Instance;

    private void Awake()
    {
        Instance = this;
    }

    public void StartNextWaveFromUpgrade()
    {
        StartCoroutine(StartNextWave());
    }

    private void Start()
    {
        StartCoroutine(StartNextWave());
    }

    private IEnumerator StartNextWave()
    {
        yield return new WaitForSeconds(waveConfig.timeBetweenWaves);
        _currentWave++;
        yield return StartCoroutine(SpawnWave());
    }

    private IEnumerator SpawnWave()
    {
        _waveActive = true;
        if (_currentWave % 5 == 0 || _currentWave == 5)
            MusicManager.Instance.SwitchToBossMusic();
        List<EnemyData> enemiesToSpawn = GetEnemiesForWave(_currentWave);

        foreach (EnemyData enemyData in enemiesToSpawn)
        {
            SpawnEnemy(enemyData);
            yield return new WaitForSeconds(waveConfig.spawnDelay);
        }
    }
    private void CheckBossWaveReward()
    {
        if (_currentWave % 5 == 0 || _currentWave == 5)
        {
            FindObjectOfType<PlayerHealth>()?.FullHeal();
            FindObjectOfType<GunShoot>()?.RefillAmmo();
        }
    }

    private List<EnemyData> GetEnemiesForWave(int wave)
    {
        List<EnemyData> enemies = new List<EnemyData>();

        switch (wave)
        {
            case 1:
                AddEnemies(enemies, waveConfig.meleeData, 2);
                break;
            case 2:
                AddEnemies(enemies, waveConfig.meleeData, 4);
                break;
            case 3:
                AddEnemies(enemies, waveConfig.rangedData, 1);
                AddEnemies(enemies, waveConfig.meleeData, 4);
                break;
            case 4:
                AddEnemies(enemies, waveConfig.rangedData, 3);
                AddEnemies(enemies, waveConfig.meleeData, 3);
                break;
            case 5:
                AddEnemies(enemies, waveConfig.bossData, 1);
                AddEnemies(enemies, waveConfig.rangedData, 2);
                break;
            default:
                int totalEnemies = _lateWaveEnemyCounts[(wave - 6) % _lateWaveEnemyCounts.Length];
                int rangedCount = Random.Range(0, totalEnemies);
                int meleeCount = totalEnemies - rangedCount;

                if (wave % 5 == 0)
                    AddEnemies(enemies, waveConfig.bossData, 1);

                AddEnemies(enemies, waveConfig.rangedData, rangedCount);
                AddEnemies(enemies, waveConfig.meleeData, meleeCount);
                break;
        }

        return enemies;
    }

    private void AddEnemies(List<EnemyData> list, EnemyData data, int count)
    {
        for (int i = 0; i < count; i++)
            list.Add(data);
    }

    private void SpawnEnemy(EnemyData data)
    {
        if (data.prefab == null) return;

        Transform spawnPoint;

        if (data == waveConfig.bossData && bossSpawnPoint != null)
            spawnPoint = bossSpawnPoint;
        else
            spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

        GameObject enemy = Instantiate(data.prefab, spawnPoint.position, Quaternion.identity);
        _aliveEnemies++; 
    }

    public void OnEnemyDied()
    {
        _aliveEnemies--;

        if (_aliveEnemies <= 0 && _waveActive)
        {
            if (_currentWave % 5 == 0 || _currentWave == 5)
                MusicManager.Instance.SwitchToNormalMusic();
            _waveActive = false;
            FindObjectOfType<GunShoot>()?.AddAmmo(12);
            CheckBossWaveReward();
            UpgradeUI.Instance.ShowUpgrades();
        }
    }
}