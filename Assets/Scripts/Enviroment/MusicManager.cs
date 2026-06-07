using UnityEngine;
using System.Collections;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioClip normalMusic;
    [SerializeField] private AudioClip bossMusic;
    [SerializeField] private float fadeSpeed = 1f;

    private void Awake()
    {
        Time.timeScale = 1f;
        Instance = this;
    }

    private void Start()
    {
        musicSource.clip = normalMusic;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void SwitchToBossMusic()
    {
        StartCoroutine(FadeToMusic(bossMusic));
    }

    public void SwitchToNormalMusic()
    {
        StartCoroutine(FadeToMusic(normalMusic));
    }

    private IEnumerator FadeToMusic(AudioClip newClip)
    {
        while (musicSource.volume > 0f)
        {
            musicSource.volume -= fadeSpeed * Time.deltaTime;
            yield return null;
        }

        musicSource.clip = newClip;
        musicSource.Play();

        while (musicSource.volume < 0.05f)
        {
            musicSource.volume += fadeSpeed * Time.deltaTime;
            yield return null;
        }

        musicSource.volume = 0.05f;
    }
}