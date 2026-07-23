using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

// ATTACH TO: the SAME GameObject as the original CircleCountDown.
//
// This does NOT modify CircleCountDown.cs. It only reads the public
// "isPlayerInRange" field - it never writes to CircleCountDown at all,
// so the gauge/countdown logic in the original script is completely
// untouched and keeps working exactly as before.
public class ClickSequenceManager : MonoBehaviour
{
    [Header("References")]
    public CircleCountDown circleCountDown;
    public SoundPlayer soundPlayer;
    public IntroSoundSequencer introSequencer;

    [Tooltip("The normal 'snap to mouse' movement script on the cursor. Gets DISABLED when the mini-game starts.")]
    public CursorReu normalCursorScript;

    [Tooltip("The heavy physics 'follow mouse' script on the cursor. Gets ENABLED when the mini-game starts.")]
    public FollowMousePhysics physicsCursorScript;

    [Header("Click Sequence Sounds")]
    [Tooltip("After sound 8, a random number of clicks (between Min and Max, inclusive) is required before sound 9 plays. Then another random count before sound 10 plays.")]
    public int minRandomClicksBeforeSound = 5;
    public int maxRandomClicksBeforeSound = 10;

    private enum ClickPhase { FixedIntro, WaitingForSound9, WaitingForSound10, ReadyForMiniGame }
    private ClickPhase phase = ClickPhase.FixedIntro;

    private readonly int[] fixedIntroSounds = { 5, 6, 7, 8 };
    private int fixedIntroClickCount = 0;
    private int clicksSincePhaseStart = 0;
    private int currentRandomThreshold = 0;
    private bool miniGameTriggered = false;
    private bool isWaitingForClickSound = false;

    void Update()
    {
        if (circleCountDown == null) return;

        bool isLeftClicked = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;

        if (circleCountDown.isPlayerInRange && isLeftClicked)
        {
            bool introStillPlaying = introSequencer != null && introSequencer.IsIntroPlaying;

            if (!isWaitingForClickSound && !introStillPlaying)
            {
                HandleClickSequence();
            }
        }
    }

    private void HandleClickSequence()
    {
        if (miniGameTriggered) return;

        switch (phase)
        {
            case ClickPhase.FixedIntro:
                fixedIntroClickCount++;
                StartCoroutine(PlayClickSoundAndWait(fixedIntroSounds[fixedIntroClickCount - 1]));

                if (fixedIntroClickCount >= fixedIntroSounds.Length)
                {
                    StartWaitingForRandomSound(ClickPhase.WaitingForSound9);
                }
                break;

            case ClickPhase.WaitingForSound9:
                clicksSincePhaseStart++;
                if (clicksSincePhaseStart >= currentRandomThreshold)
                {
                    StartCoroutine(PlayClickSoundAndWait(9));
                    StartWaitingForRandomSound(ClickPhase.WaitingForSound10);
                }
                break;

            case ClickPhase.WaitingForSound10:
                clicksSincePhaseStart++;
                if (clicksSincePhaseStart >= currentRandomThreshold)
                {
                    StartCoroutine(PlayClickSoundAndWait(10));
                    phase = ClickPhase.ReadyForMiniGame;
                }
                break;

            case ClickPhase.ReadyForMiniGame:
                TriggerMiniGame();
                break;
        }
    }

    private void StartWaitingForRandomSound(ClickPhase nextPhase)
    {
        phase = nextPhase;
        clicksSincePhaseStart = 0;
        currentRandomThreshold = Random.Range(minRandomClicksBeforeSound, maxRandomClicksBeforeSound + 1);
    }

    private IEnumerator PlayClickSoundAndWait(int index)
    {
        isWaitingForClickSound = true;

        if (soundPlayer != null && soundPlayer.sounds != null && index >= 0 && index < soundPlayer.sounds.Length && soundPlayer.sounds[index] != null)
        {
            AudioClip clip = soundPlayer.sounds[index];
            soundPlayer.PlaySound(index);
            yield return new WaitForSeconds(clip.length);
        }
        else
        {
            Debug.LogWarning($"SoundPlayer/sound at index {index} not set correctly - can't play click sound.");
        }

        isWaitingForClickSound = false;
    }

    private void TriggerMiniGame()
    {
        miniGameTriggered = true;

        if (normalCursorScript != null) normalCursorScript.enabled = false;
        else Debug.LogWarning("normalCursorScript not set on ClickSequenceManager.");

        if (physicsCursorScript != null) physicsCursorScript.enabled = true;
        else Debug.LogWarning("physicsCursorScript not set on ClickSequenceManager.");
    }
}