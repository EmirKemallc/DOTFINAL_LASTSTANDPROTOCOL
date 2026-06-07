using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private int _killCount;
    private int _highestWave;

    public int KillCount => _killCount;

    private void Awake()
    {
        Instance = this;
        _highestWave = PlayerPrefs.GetInt("HighestWave", 0);
    }

    public void AddKill()
    {
        _killCount++;
    }

    public void SaveHighestWave(int wave)
    {
        if (wave > _highestWave)
        {
            _highestWave = wave;
            PlayerPrefs.SetInt("HighestWave", wave);
            PlayerPrefs.Save();
        }
    }

    public int GetHighestWave()
    {
        return _highestWave;
    }
}