using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get;  private set; }
    
    [Header("Audio Sources")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioSource batterSoundEffectAudioSource;
    [SerializeField] private AudioSource pitcherSoundEffectAudioSource;
    [SerializeField] private AudioSource buttonClickAudioSource;
    [SerializeField] private AudioSource endGameAudioSource;
    
    [Header("music/sound effects")]
    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip confirmButtonClickAudio;
    [SerializeField] private AudioClip backButtonClickAudio;
    [SerializeField] private AudioClip endGameAudio;

    private Coroutine songEnd = null;

    public void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    public void Start()
    {
        PlayMusic(menuMusic);
    }
    
    private void OnDestroy()
    {
        if (Instance != this) return;
        SceneManager.sceneLoaded -= OnSceneLoaded;
        Instance = null;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Menu") PlayMusic(menuMusic);
    }
    
    public void PlayBatterSoundEffect(AudioClip sfx)
    {
        if (batterSoundEffectAudioSource == null || sfx == null) return;
        batterSoundEffectAudioSource.PlayOneShot(sfx);
    }

    public void PlayPitcherSoundEffect(AudioClip sfx)
    {
        if (pitcherSoundEffectAudioSource == null || sfx == null) return;
        pitcherSoundEffectAudioSource.PlayOneShot(sfx);
    }

    public void PlayConfirmButtonSoundEffect()
    {
        if (buttonClickAudioSource == null || confirmButtonClickAudio == null) return;
        buttonClickAudioSource.PlayOneShot(confirmButtonClickAudio);
    }

    public void PlayBackButtonSoundEffect()
    {
        if (buttonClickAudioSource == null || backButtonClickAudio == null) return;
        buttonClickAudioSource.PlayOneShot(backButtonClickAudio);
    }

    public void PlayEndGameSoundEffect()
    {
        if (endGameAudioSource == null || endGameAudio == null) return;
        endGameAudioSource.PlayOneShot(endGameAudio);
    }
    
    // for playing any music (menu music, lose/win music, etc)
    private void PlayMusic(AudioClip music)
    {
        CancelSongEndTracker();
        if (audioSource == null || music == null) return;
        audioSource.clip = music;
        audioSource.time = 0f;
        audioSource.Play();
        songEnd = StartCoroutine(songEndTracker(0f));
    }

    // timer ending should forcefully swap sides/end game states - song ending should swap sides
    private IEnumerator songEndTracker(float delayBeforePlayback)
    {
        if (delayBeforePlayback > 0f) yield return new WaitForSeconds(delayBeforePlayback);

        if (audioSource == null || audioSource.clip == null) yield break;

        float duration = audioSource.clip.length - audioSource.time;
        yield return new WaitForSeconds(duration);

        songEnd = null;
        if (GameManager.Instance != null && GameManager.Instance.CurrentState is PlayingGameState) GameManager.Instance.ChangeState(new EndGameState(GameManager.Instance));
    }
    // for playing music when you need to synchronize (like start of rhythm game song)
    public void PlayMusic(AudioClip music, double startTime)
    {
        CancelSongEndTracker();
        if (audioSource == null || music == null) return;
        audioSource.Stop();
        audioSource.clip = music;
        audioSource.PlayScheduled(startTime);

        float delay = Mathf.Max(0f, (float)(startTime - AudioSettings.dspTime));
        songEnd = StartCoroutine(songEndTracker(delay));
    }

    public void StopMusic()
    {
        CancelSongEndTracker();
        if (audioSource == null) return;
        audioSource.Stop();
        audioSource.clip = null;
    }

    private void CancelSongEndTracker()
    {
        if (songEnd == null) return;
        StopCoroutine(songEnd);
        songEnd = null;
    }
}
