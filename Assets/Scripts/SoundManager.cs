using UnityEngine;

public class SoundManager : MonoBehaviour
{
    [SerializeField] private AudioClip[] sounds;

    private AudioSource controls;

    private void Awake()
    {
        controls = GetComponent<AudioSource>();
    }
    public void indAudio(int indice, float volumen)
    {
        controls.PlayOneShot(sounds[indice], volumen);
    }
}
