using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    static MusicPlayer instance;

    AudioSource musicSource;

    void Awake()
    {
        musicSource = GetComponent<AudioSource>();

        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            musicSource.Play();
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
