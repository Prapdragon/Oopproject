using UnityEngine;

// This ensures an AudioSource is automatically added to the GameObject
[RequireComponent(typeof(AudioSource))]
public class SoundPlayer : MonoBehaviour
{
    [Tooltip("Drag your sound files into this array in the Inspector.")]
    public AudioClip[] sounds;

    private AudioSource audioSource;

    void Start()
    {
        // Grab the AudioSource attached to this GameObject
        audioSource = GetComponent<AudioSource>();
        PlaySound(0);
    }

    // Public method so other scripts can access it
    public void PlaySound(int index)
    {
        // Safety check: ensure the index actually exists in the array
        if (index >= 0 && index < sounds.Length)
        {
            // PlayOneShot lets sounds overlap instead of cutting each other off
            audioSource.PlayOneShot(sounds[index]);
        }
        else
        {
            Debug.LogWarning($"Trying to play sound at index {index}, but it doesn't exist!");
        }
    }
}