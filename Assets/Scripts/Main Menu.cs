using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Audio;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using System.Collections;

public class MainMenu : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] GameObject mainMenuPanel;
    [SerializeField] GameObject settingsPanel;
    [SerializeField] GameObject firstSelectedSettingsButton;
    [SerializeField] GameObject firstSelectedButton;
    [SerializeField] GameObject playerRocket;

    [Header("Input")]
    [SerializeField] InputAction backAction;
    [SerializeField] InputAction stopTesting;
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

    Resolution[] fixedResolutions;
    bool ignoreResolutionChange = false;
    bool isTestingRocket = false;

    void OnEnable()
    {
        playerInput.SwitchCurrentActionMap("UI");
        StartCoroutine(SelectButtonNextFrame(firstSelectedButton));
        playerRocket.GetComponent<Movement>().enabled = false;
        if (backAction != null)
        {
            backAction.Enable();
            backAction.performed += OnBackPerformed;
        }
        if (stopTesting != null)
        {
            stopTesting.Enable();
            stopTesting.performed += StopTestingRocket;
        }
    }

    void OnDisable()
    {
        if (backAction != null)
        {
            backAction.performed -= OnBackPerformed;
            backAction.Disable();
        }
        if (stopTesting != null)
        {
            stopTesting.performed -= StopTestingRocket;
            stopTesting.Disable();
        }
    }

    public void StartTestingGameButton()
    {
        StartTestingRocket();
    }

    void Start()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        Time.timeScale = 1f;

        SetupVolumes();
        SetupResolution();
        SetupGraphics();
        SetupMusicDropdown();
    }

    void OnBackPerformed(InputAction.CallbackContext context)
    {
        if (settingsPanel != null && settingsPanel.activeSelf)
            CloseSettings();
    }

    public void OpenSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(true);
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        playerRocket.GetComponent<Movement>().enabled = false;
        isTestingRocket = false;
        playerInput.SwitchCurrentActionMap("UI");
        StartCoroutine(SelectButtonNextFrame(firstSelectedSettingsButton));
    }

    public void CloseSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        playerInput.SwitchCurrentActionMap("UI");
        StartCoroutine(SelectButtonNextFrame(firstSelectedButton));
    }
    public void StartTestingRocket()
    {
        if (playerRocket == null) return;
            isTestingRocket = true;
            EventSystem.current.SetSelectedGameObject(null);
            playerInput.SwitchCurrentActionMap("Player");
            playerRocket.GetComponent<Movement>().enabled = true;
    }

    public void StopTestingRocket(InputAction.CallbackContext context)
    {
        if (playerRocket == null) return;
        if (isTestingRocket)
        {
            isTestingRocket = false;
            Time.timeScale = 1f;
            playerInput.SwitchCurrentActionMap("UI");
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            StartCoroutine(SelectButtonNextFrame(firstSelectedButton));
            playerRocket.GetComponent<Movement>().enabled = false;
        }
    }

    public void StartGame()
    {
        Time.timeScale = 1f;
        if (playerInput != null) playerInput.SwitchCurrentActionMap("Player");
        SceneManager.LoadScene("GameScene");
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    void SetupVolumes()
    {
        SetupVolumeSlider(masterVolumeSlider, "Master");
        SetupVolumeSlider(musicVolumeSlider, "Music");
        SetupVolumeSlider(sfxVolumeSlider, "SFX");
    }

    void SetupVolumeSlider(Slider slider, string parameter)
    {
        if (slider == null || AudioManager.Instance == null) return;

        float savedValue = AudioManager.Instance.GetVolume(parameter);
        slider.value = savedValue;

        slider.onValueChanged.RemoveAllListeners();
        slider.onValueChanged.AddListener(v => AudioManager.Instance.SetVolume(parameter, v));
    }

    void SetupResolution()
    {
        if (resolutionDropdown == null) return;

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

        Resolution currentRes = Screen.currentResolution;
        int closestIndex = 0;
        float smallestDiff = float.MaxValue;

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
        int currentIndex = MusicManager.Instance.GetCurrentDropdownIndex();
        musicDropdown.value = currentIndex > 0 ? currentIndex : savedIndex;
        musicDropdown.RefreshShownValue();
    }

    IEnumerator SelectButtonNextFrame(GameObject button)
    {
        yield return new WaitForSecondsRealtime(0.05f);
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(button);
    }
}
