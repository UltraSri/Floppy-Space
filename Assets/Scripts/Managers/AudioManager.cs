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

    public 
}
