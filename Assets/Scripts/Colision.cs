using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Colision : MonoBehaviour
{
    [SerializeField] AudioClip crash;
    [SerializeField] AudioClip success;
    [SerializeField] ParticleSystem sucssessParticles;
    [SerializeField] ParticleSystem crashParticles;

    AudioSource audioSource;
    Gamepad gamepad;
    bool isTransitioning = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void OnCollisionEnter(Collision other)
    {
        if (isTransitioning || !GetComponent<Movement>().enabled) return;

        switch (other.gameObject.tag)
        {
            case "Friendly":
                break;
            case "Finish":
                StartNextLevelSequence();
                break;
            default:
                StartCrashSequence();
                break;
        }
    }

    void StartNextLevelSequence()
    {
        isTransitioning = true;
        GetComponent<Movement>().enabled = false;
        audioSource.Stop();
        audioSource.PlayOneShot(success);
        sucssessParticles.Play();

        gamepad = Gamepad.current;
        if (gamepad != null)
            gamepad.SetMotorSpeeds(0.4f, 0.6f);

        Invoke("StopVibration", 1.5f);
        Invoke("LoadNextLevel", 2f);
    }

    void StartCrashSequence()
    {
        isTransitioning = true;
        GetComponent<Movement>().enabled = false;
        audioSource.Stop();
        audioSource.PlayOneShot(crash);
        crashParticles.Play();

        gamepad = Gamepad.current;
        if (gamepad != null)
            gamepad.SetMotorSpeeds(1f, 1f);

        Invoke("StopVibration", 0.8f);
        Invoke("ReloadLevel", 2f);
    }

    void LoadNextLevel()
{
    int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
    int totalScenes = SceneManager.sceneCountInBuildSettings;

    int nextSceneIndex = currentSceneIndex + 1;

    if (nextSceneIndex >= totalScenes || nextSceneIndex == 0)
        nextSceneIndex = 1;

    SceneManager.LoadScene(nextSceneIndex);
    GetComponent<Movement>().enabled = true;
    isTransitioning = false;
}

    void ReloadLevel()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex);
        GetComponent<Movement>().enabled = true;
        isTransitioning = false;
    }

    void StopVibration()
    {
        if (gamepad != null)
            gamepad.SetMotorSpeeds(0f, 0f);
    }
}