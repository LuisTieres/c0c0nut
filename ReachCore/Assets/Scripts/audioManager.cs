using UnityEngine;
using System.Collections; // Required for Coroutines
using System.Collections.Generic;
using UnityEngine.SceneManagement; // Required to detect scene changes

public class audioManager : MonoBehaviour
{
    // --- SINGLETON SETUP ---
    public static audioManager instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Moved this to Awake for better safety
        }
        else
        {
            Destroy(gameObject);
        }
    }
    // --- END OF SINGLETON SETUP ---

    [Header("-- Audio Sources --")]
    [Tooltip("Assign your primary Music AudioSource here")]
    [SerializeField] AudioSource musicSourceA;

    [Tooltip("Create a new AudioSource on this object and assign it here (for crossfading)")]
    [SerializeField] AudioSource musicSourceB;

    [SerializeField] AudioSource SFXSource;
    [SerializeField] AudioSource skyLoopSource;

    [Header("-- Audio Clips --")]
    public AudioClip buttonPress1;
    public AudioClip buttonPress2;
    public AudioClip collisionCrash;
    public AudioClip lavaPlop;
    public AudioClip plane;
    public AudioClip randomSFX1;
    public AudioClip randomSFX2;
    public AudioClip skyLoop;

    public AudioClip menuMusic;
    public AudioClip ingameMusic;

    // Helper to track which music source is currently the "Main" one
    private AudioSource activeMusicSource;

    // SFX Cooldown Dictionary
    private Dictionary<AudioClip, float> sfxTimer = new Dictionary<AudioClip, float>();

    private void Start()
    {
        // 1. Setup the music sources
        activeMusicSource = musicSourceA;
        musicSourceB.volume = 0; // Ensure B starts silent

        // --- THE FIX IS HERE ---
        // We wipe the clip from the source so the system thinks it is a "new" song
        // and is forced to run the play/fade logic.
        activeMusicSource.clip = null;
        // -----------------------

        // 2. Subscribe to the scene load event
        SceneManager.sceneLoaded += OnSceneLoaded;

        // 3. Manually run the logic for the scene we started in
        OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    private void OnDestroy()
    {
        // Unsubscribe when destroyed to prevent errors
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // --- AUTOMATIC SCENE LOGIC ---
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Assuming Build Index 1 is Menu, and 0 is Game
        if (scene.buildIndex == 0)
        {
            // MENU SCENE
            StopSkyLoop();
            ChangeMusic(menuMusic);
        }
        else if (scene.buildIndex == 1)
        {
            // GAME SCENE
            PlaySkyLoop();
            ChangeMusic(ingameMusic);
        }
    }

    // --- SKY LOOP LOGIC ---
    private void PlaySkyLoop()
    {
        // Only play if it isn't already playing
        if (!skyLoopSource.isPlaying)
        {
            skyLoopSource.Play();
        }
    }

    private void StopSkyLoop()
    {
        if (skyLoopSource.isPlaying)
        {
            skyLoopSource.Stop();
        }
    }

    // --- MUSIC CROSSFADE LOGIC ---
    public void ChangeMusic(AudioClip newClip)
    {
        // If the same song is requested, do nothing
        if (activeMusicSource.clip == newClip) return;

        // Stop any currently running crossfades so they don't fight
        StopAllCoroutines();

        // Start the crossfade
        StartCoroutine(CrossFadeRoutine(newClip));
    }

    IEnumerator CrossFadeRoutine(AudioClip newClip)
    {
        float fadeDuration = 1.5f; // Duration of the crossfade in seconds
        float timer = 0f;

        // Determine who is fading OUT and who is fading IN
        AudioSource outgoingSource = activeMusicSource;
        AudioSource incomingSource = (activeMusicSource == musicSourceA) ? musicSourceB : musicSourceA;

        // Prepare the incoming source
        incomingSource.clip = newClip;
        incomingSource.volume = 0;
        incomingSource.Play();

        // The loop: Gradually swap volumes
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float progress = timer / fadeDuration;

            // Outgoing fades down (1 to 0)
            outgoingSource.volume = Mathf.Lerp(1f, 0f, progress);

            // Incoming fades up (0 to 1)
            incomingSource.volume = Mathf.Lerp(0f, 1f, progress);

            yield return null; // Wait for the next frame
        }

        // Final cleanup to ensure clean values
        outgoingSource.volume = 0;
        outgoingSource.Stop();
        incomingSource.volume = 1;

        // Update our tracker so we know who is active now
        activeMusicSource = incomingSource;
    }

    // --- SFX LOGIC (UNCHANGED) ---
    public void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;

        // 1. Check if we have played this clip recently
        if (sfxTimer.ContainsKey(clip))
        {
            float endTime = sfxTimer[clip];
            if (Time.time < endTime) return; // Still on cooldown
        }

        // 2. Play the sound
        SFXSource.PlayOneShot(clip);

        // 3. Record the cooldown
        sfxTimer[clip] = Time.time + clip.length;
    }
}