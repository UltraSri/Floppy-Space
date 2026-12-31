using UnityEngine;
using System.Collections;  

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Source")]
    [SerializeField] private AudioSource musicSourceA;
    [SerializeField] private AudioSource musicSourceB;
    [SerializeField] private AudioSource sfxSource;

    [Header("Music")]
    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip[] environmentMusic;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip buttonClick;

    [Header("Settings")]
    [SerializeField] private float musicVolume = 1f;
    [SerializeField] private float fadeDuration = -2f;

    private AudioSource activateMusicSource;
    private Coroutine fadeCoroutine;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void PlayMenuMusic()
    {
        PlayMusic(menuMusic);
    }

    public void PlayEnvironmentMusic(int index)
    {
        if(index < 0 || index >= environmentMusic.Length)
        return;

        PlayMusic(environmentMusic[index]);
    }

    private void PlayMusic(AudioClip clip)
    {
        if(clip == null) return;

        if(activateMusicSource != null && activateMusicSource.clip == clip 
        && activateMusicSource.isPlaying)
        {
            return;
        }

        AudioSource nextSource = 
        activateMusicSource == musicSourceA ? musicSourceB : musicSourceA;

        nextSource.Stop();
        nextSource.clip = clip;
        nextSource.loop = true;
        nextSource.volume = 0f;
        nextSource.Play();

        if(fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
        }

        fadeCoroutine = StartCoroutine(CrossfadeMusic(activateMusicSource, nextSource));

        activateMusicSource = nextSource;
    }

    private IEnumerator CrossfadeMusic(AudioSource oldSource, AudioSource newSource)
    {
        float timer = 0f;
        float oldVolume = oldSource != null ? oldSource.volume : 0f;

        while(timer < fadeDuration)
        {
            timer += Time.deltaTime;

            float progress = Mathf.Clamp01(timer / fadeDuration);

            newSource.volume = Mathf.Lerp(0f, musicVolume, progress);

            if(oldSource != null)
            {
                oldSource.volume = Mathf.Lerp(oldVolume, 0f, progress);
            }

            yield return null;
        }

        newSource.volume = musicVolume;

        if(oldSource != null)
        {
            oldSource.Stop();
            oldSource.volume = musicVolume;
        }

        fadeCoroutine = null;
    }

    public void PlayButtonClick()
    {
        if(buttonClick != null)
        {
            sfxSource.PlayOneShot(buttonClick);
        }
    }
}
