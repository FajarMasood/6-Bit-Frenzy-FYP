using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class btnsound : MonoBehaviour
{
    public static btnsound Instance; // Singleton reference

    [SerializeField] AudioSource SFXsource;
    public AudioClip BTN;
    public AudioClip Win;

    private void Awake()
    {
       // if (Instance == null)
        //{
            //Instance = this;
          //  DontDestroyOnLoad(gameObject); // optional agar scene change hote hain
       // }
        //else
       // {
           // Destroy(gameObject);
        //}
    }

    public void PlaySFX(AudioClip clip)
    {
        SFXsource.PlayOneShot(clip);
    }

    public void PlayButtonSound()
    {
        if (BTN != null)
            SFXsource.PlayOneShot(BTN);
    }

    public void PlayWinSound()
    {
        if (Win != null)
            SFXsource.PlayOneShot(Win);
    }
}
