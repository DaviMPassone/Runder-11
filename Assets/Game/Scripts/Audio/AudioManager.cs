using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource SFXSource;

    

    public AudioClip backgroundMusic;
    public AudioClip touchOnGroundSFX;
    public AudioClip wallSlideSFX;
    public AudioClip jumpSFX;
    public AudioClip slideSFX;

    void Start()
    {
        musicSource.clip = backgroundMusic;
        musicSource.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        SFXSource.PlayOneShot(clip);
    }

    public void StopSFX()
    {
        SFXSource.Stop();
    }
}
