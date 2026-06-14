using UnityEngine;

public class SceneAudio : MonoBehaviour
{
    public AudioClip sceneMusic;

    void Start()
    {
        if (AudioManager2.instance != null)
        {
            AudioManager2.instance.PlayMusic(sceneMusic);
        }
    }
}
