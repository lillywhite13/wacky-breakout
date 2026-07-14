using Unity.VectorGraphics;
using UnityEngine;

/// <summary>
/// Manages audio 
/// </summary>
public static class AudioManager
{
    static bool initialized = false;

    static AudioSource audioSource;

    /// <summary>
    /// Initializing audio
    /// </summary>
    public static bool Initialized
    {
        get { return initialized; }
    }

    public static void Initialize(AudioSource newAudioSource)
    {
        audioSource = newAudioSource;
        initialized = true;
    }

    /// <summary>
    /// manages the music
    /// </summary>
    public static void PlayMusic(string clipName)
    {
        // load into a local variable, assign variable into the property
        // that controls playback
        AudioClip clip = Resources.Load<AudioClip>(clipName);
        audioSource.clip = clip;
        audioSource.loop = true;
        audioSource.Play();
        
    }

    /// <summary>
    /// Stops the music
    /// </summary>
    public static void StopMusic()
    {
        audioSource.Stop();
    }

    /// <summary>
    /// manage sound effects
    /// </summary>
    
    public static void PlaySoundEffect(string clipName)
    {
        // load into local variable
        AudioClip clip = Resources.Load<AudioClip>(clipName);
        audioSource.PlayOneShot(clip);
    }
}
