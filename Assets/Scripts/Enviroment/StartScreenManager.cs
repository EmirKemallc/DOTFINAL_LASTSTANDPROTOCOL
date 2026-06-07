using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

public class StartScreenManager : MonoBehaviour
{
    [SerializeField] private AudioClip startSound;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private Image blackOverlay;
    [SerializeField] private TextMeshProUGUI introText;
    [SerializeField] private string gameSceneName = "Game";

    public void OnStartButton()
    {
        StartCoroutine(StartSequence());
    }

    public void OnQuitButton()
    {
        Application.Quit();
    }

    private IEnumerator StartSequence()
    {
        if (startSound != null)
            audioSource.PlayOneShot(startSound);

        float elapsed = 0f;
        while (elapsed < 1f)
        {
            elapsed += Time.deltaTime;
            Color c = blackOverlay.color;
            c.a = Mathf.Lerp(0f, 1f, elapsed);
            blackOverlay.color = c;
            yield return null;
        }

        introText.gameObject.SetActive(true);
        yield return new WaitForSeconds(5.5f);

        SceneManager.LoadScene(gameSceneName);
    }
}