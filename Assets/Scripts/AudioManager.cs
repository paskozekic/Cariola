using System;
using UnityEngine.Audio;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public Sound[] sounds;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        foreach (Sound s in sounds)
        {
            s.source = gameObject.AddComponent<AudioSource>();
            s.source.clip = s.clip;
            s.source.volume = s.volume;
            s.source.pitch = s.pitch;
            s.source.loop = s.loop;
        }
    }

    private void Start()
    {
        ChangeVolumeMusic(PlayerPrefs.GetFloat("MusicVolume"));
        ChangeVolumeSound(PlayerPrefs.GetFloat("SoundVolume"));
        Play("MainMenu");
    }

    public void Play(string name)
    {
        Sound s = Array.Find(sounds, sound => sound.name == name);
        if (s == null) return;
        if(s.type == "music") s.source.Play();
        else s.source.PlayOneShot(s.source.clip);
    }

    public void Pitch(string name, float pitch)
    {
        Sound s = Array.Find(sounds, sound => sound.name == name);
        if (s == null) return;
        s.source.pitch = pitch;
    }

    public void Stop(string name)
    {
        Sound s = Array.Find(sounds, sound => sound.name == name);
        if (s == null) return;
        s.source.Stop();
    }

    public void StopAll()
    {
        foreach(var s in sounds)
        {
            s.source.Stop();
        }
    }

    public void ChangeVolumeMusic(float volume)
    {
        foreach (var s in sounds)
        {
            if (s.type == "music")
            {
                s.source.volume = volume;
            }
        }
    }

    public void ChangeVolumeSound(float volume)
    {
        foreach (var s in sounds)
        {
            if (s.type == "sound") s.source.volume = volume;
        }
    }
}
