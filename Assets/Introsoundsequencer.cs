using UnityEngine;
using System.Collections;

// ATTACH TO: the SAME GameObject as the original SoundPlayer.
//
// This does NOT modify SoundPlayer.cs. It only calls SoundPlayer's
// public PlaySound() method and reads its public "sounds" array.
//
// SoundPlayer.Start() already auto-plays sounds[0] once, on its own.
// This script waits for that clip to finish, then continues playing
// sounds[1] .. sounds[introEndIndex] in sequence, and exposes
// IsIntroPlaying so other scripts (like ClickSequenceManager) know
// whether it's safe to play a click sound yet.
public class IntroSoundSequencer : MonoBehaviour
{
    [Tooltip("Drag the SoundPlayer that is on this same GameObject.")]
    public SoundPlayer soundPlayer;

    [Tooltip("Last index (inclusive) of the intro sequence. SoundPlayer already auto-plays index 0, so this continues from index 1 up to this index.")]
    public int introEndIndex = 4;

    public bool IsIntroPlaying { get; private set; }

    void Start()
    {
        if (soundPlayer == null) soundPlayer = GetComponent<SoundPlayer>();
        StartCoroutine(RunIntroSequence());
    }

    private IEnumerator RunIntroSequence()
    {
        IsIntroPlaying = true;

        if (soundPlayer == null || soundPlayer.sounds == null || soundPlayer.sounds.Length == 0)
        {
            IsIntroPlaying = false;
            yield break;
        }

        // Wait out sound 0, which SoundPlayer.Start() already triggered by itself.
        if (soundPlayer.sounds[0] != null)
        {
            yield return new WaitForSeconds(soundPlayer.sounds[0].length);
        }

        int lastIndex = Mathf.Min(introEndIndex, soundPlayer.sounds.Length - 1);

        for (int i = 1; i <= lastIndex; i++)
        {
            AudioClip clip = soundPlayer.sounds[i];
            if (clip == null) continue;

            soundPlayer.PlaySound(i);
            yield return new WaitForSeconds(clip.length);
        }

        IsIntroPlaying = false;
    }
}