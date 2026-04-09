using UnityEngine;

public class MusicManager : MonoBehaviour
{
    private static MusicManager instance;
    private AudioSource source;

    public static void EnsureExists()
    {
        if (instance != null) return;

        GameObject go = new GameObject("MusicManager");
        go.AddComponent<MusicManager>();
    }

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        source = gameObject.AddComponent<AudioSource>();
        source.loop = true;
        source.playOnAwake = false;
        source.volume = PlayerPrefs.GetFloat("MasterVolume", 0.7f);

        AudioClip clip = Resources.Load<AudioClip>("Audio/BattleBGM");
        if (clip != null)
        {
            source.clip = clip;
            source.Play();
        }
    }

    private void Update()
    {
        if (source != null)
        {
            source.volume = PlayerPrefs.GetFloat("MasterVolume", 0.7f);
        }
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }
}
