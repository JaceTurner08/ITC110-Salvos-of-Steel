
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class GameAudioManager : MonoBehaviour
{
    public static GameAudioManager Instance;

    [Header("Audio Mixer")]
    public AudioMixer audioMixer;

    [Header("Menu Music")]
    public AudioClip menuMusic;

    [Header("Map Music")]
    public AudioClip tropicalMadnessMusic;
    public AudioClip icebergQuartersMusic;
    public AudioClip woodenLagoonMusic;

    private AudioSource musicSource;

    private void Awake()
    {
        // Prevent duplicate audio managers.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Create the music AudioSource.
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.playOnAwake = false;

        // Keep music separate from sound effects.
        musicSource.spatialBlend = 0f;

        // Listen for scene changes.
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        PlayMusicForCurrentScene();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayMusicForCurrentScene();
    }

    private void PlayMusicForCurrentScene()
    {
        string sceneName = SceneManager.GetActiveScene().name;

        AudioClip clipToPlay = null;

        switch (sceneName)
        {
            case "menu":
                clipToPlay = menuMusic;
                break;

            case "0":
                clipToPlay = tropicalMadnessMusic;
                break;

            case "Iceberg Quarters":
                clipToPlay = icebergQuartersMusic;
                break;

            case "Wooden Lagoon":
                clipToPlay = woodenLagoonMusic;
                break;
        }

        // Stop this manager's music in unassigned scenes.
        // This leaves the ship-selection scenes alone.
        if (clipToPlay == null)
        {
            musicSource.Stop();
            musicSource.clip = null;
            return;
        }

        // Avoid restarting the same soundtrack.
        if (musicSource.clip == clipToPlay && musicSource.isPlaying)
            return;

        musicSource.Stop();
        musicSource.clip = clipToPlay;
        musicSource.Play();
    }

    // Play an individual sound effect.
    public void PlaySound(AudioClip clip, AudioMixerGroup mixerGroup)
    {
        if (clip == null)
            return;

        GameObject soundObject = new GameObject("OneShotSound");

        soundObject.transform.position = transform.position;

        AudioSource source = soundObject.AddComponent<AudioSource>();

        source.clip = clip;
        source.outputAudioMixerGroup = mixerGroup;
        source.spatialBlend = 0f;

        source.Play();

        Destroy(soundObject, clip.length);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Instance = null;
        }
    }
}
