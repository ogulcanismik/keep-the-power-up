using System;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Audio Clips")]
    public AudioClip backgroundMusic;
    public AudioClip clickSound;
    public AudioClip connectSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (Instance == null) { Instance = this;  DontDestroyOnLoad(this.gameObject); }
        else { Destroy(Instance.gameObject); Instance = this;};

        musicSource.clip = backgroundMusic;
        musicSource.Play();
    }

    public void PlaySFX(String clipName)
    {
        switch (clipName)
        {
            case "Click":
                sfxSource.PlayOneShot(clickSound);
                break;
            case "Connect":
                sfxSource.PlayOneShot(connectSound);
                break;
            default:
                Debug.Log("Unknown SFX clip: " + clipName);
                break;
        }
    }

}
