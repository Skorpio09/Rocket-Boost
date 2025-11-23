using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Audio;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using System.Collections;

public class PauseMenu : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] GameObject pauseMenuUI;
    [SerializeField] GameObject settingsPanel;
    [SerializeField] GameObject firstSelectedPauseButton;
    [SerializeField] GameObject firstSelectedSettingsButton;

    [Header("Input")]
    [SerializeField] InputAction pauseAction;
    [SerializeField] InputAction backAction;
    [SerializeField] PlayerInput playerInput;

    [Header("Audio")]
    [SerializeField] AudioMixer audioMixer;
    [SerializeField] Slider masterVolumeSlider;
    [SerializeField] Slider musicVolumeSlider;
    [SerializeField] Slider sfxVolumeSlider;
    [SerializeField] TMP_Dropdown musicDropdown;

    [Header("Graphics Settings")]
    [SerializeField] TMP_Dropdown resolutionDropdown;
    [SerializeField] TMP_Dropdown graphicsDropdown;

    bool isPaused;
    Resolution[] fixedResolutions;
    bool ignoreResolutionChange = false;

    void OnEnable()
    {
        if (pauseAction != null)
        {
            pauseAction.Enable();
            pauseAction.performed += OnPausePerformed;
        }

        if (backAction != null)
        {
            backAction.Enable();
            backAction.performed += OnBackPerformed;
        }
    }

    void OnDisable()
    {
        if (pauseAction != null)
        {
            pauseAction.performed -= OnPausePerformed;
            pauseAction.Disable();
        }

        if (backAction != null)
        {
            backAction.performed -= OnBackPerformed;
            backAction.Disable();
        }
    }


    void OnPausePerformed(InputAction.CallbackContext context)
    {
        if (isPaused)
        {
            if (settingsPanel != null && settingsPanel.activeSelf)
                CloseSettings();
            else
                Resume();
        }
        else
        {
            Pause();
        }
    }

    void OnBackPerformed(InputAction.CallbackContext context)
    {
        if (!isPaused) return;

        if (settingsPanel != null && settingsPanel.activeSelf)
            CloseSettings();
        else
            Resume();
    }

    void Pause()
    {
        if (pauseMenuUI != null) pauseMenuUI.SetActive(true);
        if (playerInput != null) playerInput.SwitchCurrentActionMap("UI");

        Time.timeScale = 0f;
        isPaused = true;

        // Show cursor in menus
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        StartCoroutine(SelectButtonNextFrame(firstSelectedPauseButton));
    }

    public void Resume()
    {
        if (pauseMenuUI != null) pauseMenuUI.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (playerInput != null) playerInput.SwitchCurrentActionMap("Player");

        Time.timeScale = 1f;
        isPaused = false;

        // Hide cursor when returning to gameplay
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        EventSystem.current.SetSelectedGameObject(null);
    }

    public void OpenSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(true);
        if (pauseMenuUI != null) pauseMenuUI.SetActive(false);
        StartCoroutine(SelectButtonNextFrame(firstSelectedSettingsButton));
    }

    public void CloseSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (pauseMenuUI != null) pauseMenuUI.SetActive(true);
        StartCoroutine(SelectButtonNextFrame(firstSelectedPauseButton));
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        if (playerInput != null) playerInput.SwitchCurrentActionMap("Player");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        if (playerInput != null)
            playerInput.SwitchCurrentActionMap("Player");

        SceneManager.LoadScene("MainMenu");
    }

   void SetupVolumes()
{
    StartCoroutine(SetupVolumeSlidersWhenReady());
}

    IEnumerator SetupVolumeSlidersWhenReady()
    {
        // Wait until the AudioManager singleton exists
        while (AudioManager.Instance == null)
            yield return null;

        SetupVolumeSlider(masterVolumeSlider, "Master");
        SetupVolumeSlider(musicVolumeSlider, "Music");
        SetupVolumeSlider(sfxVolumeSlider, "SFX");
    }
IEnumerator Start()
{
    // Wait until the persistent AudioManager exists
    while (AudioManager.Instance == null)
        yield return null;

    // Initialize sliders safely
    AudioManager.Instance.InitSlider(masterVolumeSlider, "Master");
    AudioManager.Instance.InitSlider(musicVolumeSlider, "Music");
    AudioManager.Instance.InitSlider(sfxVolumeSlider, "SFX");

    // Other setup
    SetupResolution();
    SetupGraphics();
    SetupMusicDropdown();

    if (pauseMenuUI != null) pauseMenuUI.SetActive(false);
    if (settingsPanel != null) settingsPanel.SetActive(false);
    Time.timeScale = 1f;

    Cursor.lockState = CursorLockMode.Locked;
    Cursor.visible = false;
}

void SetupVolumeSlider(Slider slider, string parameter)
{
    if (slider == null || AudioManager.Instance == null) return;

    // ✅ Always pull the current saved value
    float savedValue = AudioManager.Instance.GetVolume(parameter);
    slider.value = savedValue;

    // ✅ Update the volume in AudioManager when the slider moves
    slider.onValueChanged.RemoveAllListeners();
    slider.onValueChanged.AddListener(v => AudioManager.Instance.SetVolume(parameter, v));
}


    void SetVolume(string mixerParam, float value)
    {
        float dB = Mathf.Log10(Mathf.Clamp(value, 0.0001f, 1f)) * 20;
        audioMixer.SetFloat(mixerParam, dB);
        PlayerPrefs.SetFloat(mixerParam + "Value", value);
        PlayerPrefs.Save();
    }

    void SetupResolution()
{
    if (resolutionDropdown == null) return;

    // Fixed resolutions to show
    fixedResolutions = new Resolution[]
    {
        new Resolution { width = 1920, height = 1080 },
        new Resolution { width = 2560, height = 1440 },
        new Resolution { width = 3840, height = 2160 }
    };

    resolutionDropdown.ClearOptions();
    var options = new System.Collections.Generic.List<string>();
    foreach (var res in fixedResolutions)
        options.Add($"{res.width} x {res.height}");
    resolutionDropdown.AddOptions(options);

    // Get the current monitor resolution
    Resolution currentRes = Screen.currentResolution;
    int closestIndex = 0;
    float smallestDiff = float.MaxValue;

    // Find the closest match among fixed resolutions
    for (int i = 0; i < fixedResolutions.Length; i++)
    {
        float diff = Mathf.Abs(fixedResolutions[i].width - currentRes.width) + Mathf.Abs(fixedResolutions[i].height - currentRes.height);
        if (diff < smallestDiff)
        {
            smallestDiff = diff;
            closestIndex = i;
        }
    }

    ignoreResolutionChange = true;
    resolutionDropdown.value = closestIndex;
    ignoreResolutionChange = false;

    ApplyResolution(closestIndex);

    resolutionDropdown.onValueChanged.RemoveAllListeners();
    resolutionDropdown.onValueChanged.AddListener(index =>
    {
        if (!ignoreResolutionChange)
            ApplyResolution(index);
    });
}

    void ApplyResolution(int index)
    {
        if (index < 0 || index >= fixedResolutions.Length) return;
        Resolution res = fixedResolutions[index];
        Screen.SetResolution(res.width, res.height, FullScreenMode.FullScreenWindow);
        PlayerPrefs.SetInt("ResolutionIndex", index);
        PlayerPrefs.Save();
    }

    void SetupGraphics()
    {
        if (graphicsDropdown == null) return;

        graphicsDropdown.ClearOptions();
        var options = new System.Collections.Generic.List<string>(QualitySettings.names);
        graphicsDropdown.AddOptions(options);

        int savedQuality = PlayerPrefs.GetInt("Graphics", QualitySettings.GetQualityLevel());
        savedQuality = Mathf.Clamp(savedQuality, 0, QualitySettings.names.Length - 1);

        graphicsDropdown.value = savedQuality;
        graphicsDropdown.RefreshShownValue();

        graphicsDropdown.onValueChanged.RemoveAllListeners();
        graphicsDropdown.onValueChanged.AddListener(SetGraphics);

        QualitySettings.SetQualityLevel(savedQuality, true);
    }

    public void SetGraphics(int index)
    {
        if (index < 0 || index >= QualitySettings.names.Length) return;
        QualitySettings.SetQualityLevel(index, true);
        PlayerPrefs.SetInt("Graphics", index);
        PlayerPrefs.Save();
    }

    void SetupMusicDropdown()
{
    if (musicDropdown == null || MusicManager.Instance == null) return;

    musicDropdown.ClearOptions();
    var options = new System.Collections.Generic.List<string> { "None" };
    foreach (var clip in MusicManager.Instance.musicClips)
        options.Add(clip.name);

    musicDropdown.AddOptions(options);
    musicDropdown.onValueChanged.AddListener(index =>
    {
        MusicManager.Instance.SetMusic(index);
    });

    int savedIndex = PlayerPrefs.GetInt("SelectedMusicIndex", 0);

    // Ensure dropdown matches currently playing music
    int currentIndex = MusicManager.Instance.GetCurrentDropdownIndex();
    musicDropdown.value = currentIndex > 0 ? currentIndex : savedIndex;
    musicDropdown.RefreshShownValue();
}


    public void SetMusicFromDropdown(int index)
    {
        if (MusicManager.Instance != null)
            MusicManager.Instance.PlayMusic(index);
        PlayerPrefs.SetInt("SelectedMusicIndex", index);
        PlayerPrefs.Save();
    }

    IEnumerator SelectButtonNextFrame(GameObject button)
    {
        yield return new WaitForSecondsRealtime(0.05f);
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(button);
    }
} 