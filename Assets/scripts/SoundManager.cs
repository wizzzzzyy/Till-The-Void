using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class SoundManager : MonoBehaviour
{

public static SoundManager sm;
public AudioSource audioSource;
public AudioClip starSound , rubySound , gameOverSound;

public void Awake()
    {
        if(sm==null)
        {
            sm = this;
        }
    }
public void StarSound()
    {
    audioSource.clip = starSound;
    audioSource.Play();
    }
public void RubySound()
    {
    audioSource.clip = rubySound;
    audioSource.Play();
    }
public void GameOverSound()
    {
    audioSource.clip = gameOverSound;
    audioSource.Play();
    }
}
