using UnityEngine;

public class AudioManager2 : MonoBehaviour
{
    public static AudioManager2 instance;
    public AudioSource musicSource;


    public void PlayMusic(AudioClip clip)
    {
        if (musicSource.clip != clip)
        {
            musicSource.clip = clip;
            musicSource.Play();
        }
    }
}
