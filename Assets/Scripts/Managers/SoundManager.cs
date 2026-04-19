using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;
    
    [SerializeField] private AudioSource soundPrefab;

    [SerializeField] private AudioSource mainTheme;
    [SerializeField] private AudioSource showTheme;
    [SerializeField] private AudioClip gameOverTheme;


    void Awake()
    {
        instance = this;
    }

    public void PlaySoundClip(AudioClip clip, Transform spawnTransform, float volume, float pitch)
    {
        AudioSource audioSource = Instantiate(soundPrefab, spawnTransform.position, Quaternion.identity);

        audioSource.clip = clip;
        audioSource.volume = volume;
        audioSource.pitch = pitch;
        audioSource.Play();

        float clipLength = audioSource.clip.length;

        Destroy(audioSource.gameObject, clipLength);
    }

    public void SwitchToMain()
    {
        showTheme.Stop();
        mainTheme.Play();
    }

    public void SwitchToShow()
    {
        mainTheme.Pause();
        showTheme.Play();
    }

    public void GameEnd()
    {
        mainTheme.Stop();
        PlaySoundClip(gameOverTheme, transform, 0.5f, 1f);
    }
}
