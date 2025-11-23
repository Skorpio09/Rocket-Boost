using UnityEngine;
using UnityEngine.SceneManagement;
public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;
    public AudioSource musicSource;
    public AudioClip[] musicClips;
    private int currentTrackIndex = -1;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            int savedIndex = PlayerPrefs.GetInt("SelectedMusicIndex", 0);
            if (savedIndex > 0)
            {
                int clipIndex = savedIndex - 1;
                if (clipIndex >= 0 && clipIndex < musicClips.Length)
                {
                    currentTrackIndex = clipIndex;
                    musicSource.clip = musicClips[clipIndex];
                    musicSource.loop = true;
                    musicSource.Play();
                }
            }
        }
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return; 
        }
    }

    public void SetMusic(int dropdownIndex)
    {
        if (dropdownIndex == 0)
        {
            StopMusic();
            PlayerPrefs.SetInt("SelectedMusicIndex", 0);
            PlayerPrefs.Save();
            return;
        }

        int clipIndex = dropdownIndex - 1;
        if (clipIndex < 0 || clipIndex >= musicClips.Length) return;
        if (currentTrackIndex == clipIndex && musicSource.isPlaying) return;
        PlayMusic(clipIndex);
        PlayerPrefs.SetInt("SelectedMusicIndex", dropdownIndex);
        PlayerPrefs.Save();
    }

    public void PlayMusic(int clipIndex)
    {
        if (musicClips == null || clipIndex < 0 || clipIndex >= musicClips.Length) return;
        currentTrackIndex = clipIndex;
        musicSource.clip = musicClips[clipIndex];
        musicSource.loop = true;
        musicSource.Play();
    }

    public void StopMusic()
    {
        musicSource.Stop();
        musicSource.clip = null;
        currentTrackIndex = -1;
    }

    public int GetCurrentDropdownIndex()
    {
        return currentTrackIndex >= 0 ? currentTrackIndex + 1 : 0;
    }

}
