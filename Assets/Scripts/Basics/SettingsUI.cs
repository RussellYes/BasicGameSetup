using System;
using System.Collections;
using TMPro;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SettingsUI : MonoBehaviour
{
    SFXManager SFXManager => SFXManager.Instance;

    public static event Action NewGameEvent;

    [Header("UI")]
    [SerializeField] private GameObject settingsHolder;
    [SerializeField] private Button openButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button newGameRequestButton;
    [SerializeField] private GameObject newGameRequestHolder;
    [SerializeField] private Button newGameConfirmButton;
    [SerializeField] private Button newGameCancelButton;
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;
    [SerializeField] private CanvasGroup canvasGroup;

    [Header("Icons")]
    [SerializeField] private GameObject xMusicIcon; // Icon for muted music
    [SerializeField] private GameObject xSFXIcon;   // Icon for muted SFX

    [Header("Audio")]
    [SerializeField] private AudioClip sliderSFX; // Sound effect to play when adjusting the SFX slider
    [SerializeField] private AudioClip musicPreview; // Music clip to play when adjusting the music slider
    private AudioClip originalMusicClip; // Track the original music clip
    private bool isMenuOpen;

    [Header("SFX")]
    [SerializeField] private AudioClip[] singleButtonSFX;
    [SerializeField] private AudioClip[] doubleButtonSFX;


    private void OnEnable()
    {
        openButton.onClick.AddListener(OpenSettings);
        closeButton.onClick.AddListener(CloseSettings);
        quitButton.onClick.AddListener(QuitGame);
        newGameRequestButton.onClick.AddListener(NewGameRequest);
        newGameConfirmButton.onClick.AddListener(StartNewGame);
        newGameCancelButton.onClick.AddListener(CancelNewGameRequest);
        // Set up slider listeners
        if (musicVolumeSlider != null)
        {
            musicVolumeSlider.onValueChanged.AddListener(SetMusicVolume);
        }

        if (sfxVolumeSlider != null)
        {
            sfxVolumeSlider.onValueChanged.AddListener(SetSFXVolume);
        }
    }
    private void OnDisable()
    {
        openButton.onClick.RemoveListener(OpenSettings);
        closeButton.onClick.RemoveListener(CloseSettings);
        quitButton.onClick.RemoveListener(QuitGame);
        newGameRequestButton.onClick.RemoveListener(NewGameRequest);
        newGameConfirmButton.onClick.RemoveListener(StartNewGame);  
        newGameCancelButton.onClick.RemoveListener(CancelNewGameRequest);
        musicVolumeSlider.onValueChanged.RemoveListener(SetMusicVolume);
        sfxVolumeSlider.onValueChanged.RemoveListener(SetSFXVolume);
    }

    private void Start()
    {
        isMenuOpen = false;
        settingsHolder.SetActive(false);
        SetUpSounds();
        // Initialize icon states based on current volumes
        UpdateMusicIcon();
        UpdateSFXIcon();
    }

    private void OpenSettings()
    {
        Debug.Log("SettingsUI OpenSettings");
        DoubleButtonClick();
        isMenuOpen = true;
        settingsHolder.SetActive(true);

        Time.timeScale = 0f; // Pause the game

        // Store the original music clip
        originalMusicClip = MusicManager.Instance.GetCurrentClip();

        // Mute music and SFX when the menu is opened
        MusicManager.Instance.PauseMusic();
        MusicManager.Instance.MuteMusic(true);
        SFXManager.Instance.MuteSFX(true);

        // Play the setting menu music
        if (musicPreview != null)
        {
            MusicManager.Instance.PlayMusic(musicPreview);
        }
        StartCoroutine(FadeInSettings());
    }

    private IEnumerator FadeInSettings()
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f; // Start invisible
            float fadeDuration = 0.3f; // Duration of fade in seconds
            float elapsedTime = 0f;

            // Fade in using unscaled time (works while game is paused)
            while (elapsedTime < fadeDuration)
            {
                elapsedTime += Time.unscaledDeltaTime;
                canvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsedTime / fadeDuration);
                yield return null;
            }

            canvasGroup.alpha = 1f; // Ensure fully visible
        }
    }

    private void CloseSettings()
    {
        Debug.Log("SettingsUI CloseSettings");
        StartCoroutine(FadeOutSettings());
    }

    private IEnumerator FadeOutSettings()
    {
        if (canvasGroup != null)
        {
            float fadeDuration = 0.3f; // Duration of fade in seconds
            float elapsedTime = 0f;
            float startAlpha = canvasGroup.alpha;

            // Fade out using unscaled time (works while game is paused)
            while (elapsedTime < fadeDuration)
            {
                elapsedTime += Time.unscaledDeltaTime;
                canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, elapsedTime / fadeDuration);
                yield return null;
            }

            canvasGroup.alpha = 0f; // Ensure fully invisible
        }

        // Now perform the cleanup after fade completes
        settingsHolder.SetActive(false);

        // Stop the sample music and resume the original music
        MusicManager.Instance.StopMusic();

        // Get the original music clip
        if (originalMusicClip != null)
        {
            MusicManager.Instance.PlayMusic(originalMusicClip);
        }

        // Unmute music and SFX when the menu is closed
        MusicManager.Instance.MuteMusic(false);
        SFXManager.Instance.MuteSFX(false);
        isMenuOpen = false;
        DoubleButtonClick();
        Time.timeScale = 1f; // Resume the game
        canvasGroup.alpha = 1f; // Reset alpha for next time
    }

    private void SetUpSounds()
    {
        // Initialize slider values to current volumes without triggering mute logic
        if (musicVolumeSlider != null)
        {
            musicVolumeSlider.SetValueWithoutNotify(MusicManager.Instance.GetMusicVolume());
        }
        if (sfxVolumeSlider != null)
        {
            sfxVolumeSlider.SetValueWithoutNotify(SFXManager.Instance.GetSFXVolume());
        }
    }


    public void SetMusicVolume(float volume)
    {
        // Temporarily unmute music if the menu is open
        if (isMenuOpen)
        {
            MusicManager.Instance.MuteMusic(false);
        }

        // Set the music volume
        MusicManager.Instance.SetMusicVolume(volume);
        UpdateMusicIcon(); // Update the music icon when volume changes

        // Play a preview of the music when adjusting the slider
        if (musicPreview != null)
        {
            MusicManager.Instance.PlayMusic(musicPreview);
        }

        // Re-mute music if the menu is still open
        if (isMenuOpen)
        {
            StartCoroutine(ReMuteMusicAfterDelay());
        }
    }

    private IEnumerator ReMuteMusicAfterDelay()
    {
        yield return new WaitForSecondsRealtime(0.1f); // Wait for a short delay

        if (isMenuOpen) // Only re-mute if the menu is still open
        {
            MusicManager.Instance.MuteMusic(true);
        }
    }

    public void SetSFXVolume(float volume)
    {
        // Temporarily unmute SFX if the menu is open
        if (isMenuOpen)
        {
            SFXManager.Instance.MuteSFX(false);
        }

        // Set the SFX volume
        SFXManager.Instance.SetSFXVolume(volume);
        UpdateSFXIcon(); // Update the SFX icon when volume changes

        // Play a sound effect when adjusting the SFX slider
        if (sliderSFX != null)
        {
            SFXManager.Instance.PlaySFX(sliderSFX);
        }

        // Re-mute SFX if the menu is still open
        if (isMenuOpen)
        {
            StartCoroutine(ReMuteSFXAfterDelay());
        }
    }

    private IEnumerator ReMuteSFXAfterDelay()
    {
        yield return new WaitForSecondsRealtime(0.1f); // Wait for a short delay

        if (isMenuOpen) // Only re-mute if the menu is still open
        {
            SFXManager.Instance.MuteSFX(true);
        }
    }

    private void UpdateMusicIcon()
    {
        // Enable the icon if volume is 0, otherwise disable it
        xMusicIcon.SetActive(MusicManager.Instance.GetMusicVolume() == 0);
    }

    private void UpdateSFXIcon()
    {
        // Enable the icon if volume is 0, otherwise disable it
        xSFXIcon.SetActive(SFXManager.Instance.GetSFXVolume() == 0);
    }

    private void NewGameRequest()
    {
        Debug.Log("SettingsUI NewGameRequest");
        newGameRequestHolder.SetActive(true);
        DoubleButtonClick();
    }

    private void StartNewGame()
    {
        Debug.Log("SettingsUI StartNewGame");
        NewGameEvent?.Invoke();
        Time.timeScale = 1f; // Ensure time scale is reset
        DoubleButtonClick();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void CancelNewGameRequest()
    {
        Debug.Log("SettingsUI CancelNewGame");
        newGameRequestHolder.SetActive(false);
        DoubleButtonClick();
    }

    private void SingleButtonClick()
    {
        if (singleButtonSFX.Length > 0)
        {
            int randomIndex = UnityEngine.Random.Range(0, singleButtonSFX.Length);
            SFXManager.Instance.PlaySFX(singleButtonSFX[randomIndex]);
        }
    }

    private void DoubleButtonClick()
    {
        if (doubleButtonSFX.Length > 0)
        {
            int randomIndex = UnityEngine.Random.Range(0, doubleButtonSFX.Length);
            SFXManager.Instance.PlaySFX(doubleButtonSFX[randomIndex]);
        }
    }

    private void QuitGame()
    {
        DoubleButtonClick();
        Debug.Log("Quit");
        Application.Quit();
    }

}
