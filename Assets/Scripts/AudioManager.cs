using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioSource backgroundAudioSource;
    [SerializeField] private AudioSource effectAudioSource;

    [SerializeField] private AudioClip backGroundClip;
    [SerializeField] private AudioClip jumpClip;
    [SerializeField] private AudioClip damageClip;
     [SerializeField] private AudioClip waterClip;

    // Start is called before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayBackGroundMusic();
    }

    // Update is called once per frame
    void Update()
    {
    }

    public void PlayBackGroundMusic()
    {
        backgroundAudioSource.clip = backGroundClip;
        backgroundAudioSource.Play();
    }

    public void PlayDamageSound()
    {
    effectAudioSource.PlayOneShot(damageClip);
    }

    public void PlayJumpSound()
    {
    effectAudioSource.PlayOneShot(jumpClip);
    }

    public void PlayWaterSound()
    {
    effectAudioSource.PlayOneShot(waterClip);
    }


}
