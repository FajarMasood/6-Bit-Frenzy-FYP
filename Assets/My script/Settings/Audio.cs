using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Audio : MonoBehaviour
{
    public static Audio Instance;  // <-- capital I

    [SerializeField] private AudioSource Musicsource;
    [SerializeField] private AudioSource SFXsource;
    public AudioClip Background;

    private void Awake()
    {
       /* if (Instance != null && Instance != this)  // <-- capital I
        {
            Destroy(this.gameObject); // duplicate ko destroy karo
        }
        else
        {
            Instance = this;  // <-- capital I
            DontDestroyOnLoad(this.gameObject);
        }*/
    }

    private void Start()
    {
        if (Background != null)
        {
            Musicsource.clip = Background;
            Musicsource.loop = true;
            Musicsource.Play();
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip != null)
            SFXsource.PlayOneShot(clip);
    }

    public void StopMusic()
    {
        Musicsource.Stop();
    }
}
