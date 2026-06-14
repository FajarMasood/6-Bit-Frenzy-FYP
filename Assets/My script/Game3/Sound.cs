using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sound : MonoBehaviour
{
    public static Sound Instance;  // Singleton reference

    [SerializeField] AudioSource Musicsource;
    [SerializeField] AudioSource SFXsource;
    
    public AudioClip BTN;
    public AudioClip background;
    public AudioClip Correct;

    private void Awake()
    {
       if (Instance == null)
        {
            Instance = this;
            //DontDestroyOnLoad(gameObject); // Keep across scenes if needed
        }
        else
        {
           // Destroy(gameObject);
        }
    }

    private void Start()
    {
        Musicsource.clip = background;
        Musicsource.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        SFXsource.PlayOneShot(clip);
    }
}

