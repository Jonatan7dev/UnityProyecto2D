using UnityEngine;

public class AudioController : MonoBehaviour
{
    private AudioSource fuente;
    public AudioClip clipDisparo;

    private void Awake()
    {
        fuente = GetComponent<AudioSource>();
    }

    public void AudioDisparo()
    {
        if (fuente == null) return;

        fuente.clip = clipDisparo;
        fuente.Play();
    }
}
