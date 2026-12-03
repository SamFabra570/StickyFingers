using System;
using System.Collections;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;
    
    [Header("Normal Music")]
    [SerializeField] private AudioClip normalIntro;
    [SerializeField] private AudioClip normalTrack;

    [Header("Final Music")]
    [SerializeField] private AudioClip finalIntro;
    [SerializeField] private AudioClip finalTrack;

    [Header("References")]
    [SerializeField] private AudioSource introPlayer;
    [SerializeField] private AudioSource loopPlayer;

    private Coroutine musicRoutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        introPlayer.clip = normalIntro;
        introPlayer.loop = false;
        
        loopPlayer.clip = normalTrack;
        loopPlayer.loop = true;
        
        loopPlayer.Play();
        loopPlayer.Pause();
        
        introPlayer.Play();
        
        loopPlayer.PlayScheduled(AudioSettings.dspTime + normalIntro.length);
    }

    public void PlayFinalMusic()
    {
        introPlayer.clip = finalIntro;
        introPlayer.loop = false;
        
        loopPlayer.clip = finalTrack;
        loopPlayer.loop = true;
        
        loopPlayer.Play();
        loopPlayer.Pause();
        
        introPlayer.Play();
        
        loopPlayer.PlayScheduled(AudioSettings.dspTime + finalIntro.length); 
    }
}
