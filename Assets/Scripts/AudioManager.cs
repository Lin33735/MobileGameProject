using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    [Header("ButtonSFX")]
    public AudioSource audioSource;
    public AudioClip clickSound;
    public AudioClip attackSound;
    
    public void PlayClickSound()
    {
        audioSource.PlayOneShot(clickSound);
    }

    public void PlayAttackSound()
    {
        audioSource.PlayOneShot(attackSound);
    }
}
