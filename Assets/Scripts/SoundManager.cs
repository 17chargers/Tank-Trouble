using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    static public SoundManager S;

    [Header("Inscribed")]
    public AudioClip playerShot;
    public AudioClip enemyShot;
    public AudioClip tankDestroyed;
    public AudioClip winJingle;
    public AudioClip loseJingle;
    public AudioClip ricochet;
    public float masterVolume = 0.2f;
    public float minInterval = 0.05f;

    [Header("Dynamic")]
    public AudioSource source;
    public Dictionary<AudioClip, float> lastPlayed = new Dictionary<AudioClip, float>();

    void Awake(){
        S = this;
        source = gameObject.AddComponent<AudioSource>();
        source.spatialBlend = 0f;
    }

    public void Play(AudioClip clip, float volume = 1f){
        if (clip == null) return;

        float last;
        if(lastPlayed.TryGetValue(clip, out last) && Time.time - last < minInterval) return;
        lastPlayed[clip] = Time.time;

        source.PlayOneShot(clip, volume * masterVolume);
    }
}
