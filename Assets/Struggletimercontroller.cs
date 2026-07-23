using UnityEngine;
using UnityEngine.InputSystem;

// ATTACH TO: the SAME GameObject as the original FollowMousePhysics.
//
// This does NOT modify CursorFollow.cs (FollowMousePhysics) at all.
// It only reads/writes FollowMousePhysics's public fields
// (downwardForce, enabled) from the outside, using GetComponent.
public class StruggleTimerController : MonoBehaviour
{
    [Header("References")]
    public FollowMousePhysics physicsCursorScript;

    [Tooltip("The normal 'snap to mouse' cursor script. Gets RE-ENABLED once the struggle timer runs out.")]
    public CursorReu normalCursorScript;

    public SoundPlayer soundPlayer;

    [Header("Struggle Timer")]
    [Tooltip("Total duration (seconds) for the downward force to build up from normal to max.")]
    public float struggleDuration = 30f;

    [Tooltip("How many times heavier the downward force becomes by the end (e.g. 3 = 3x heavier).")]
    public float maxDownwardForceMultiplier = 3f;

    [Tooltip("How fast the mouse must move upward (per second) to count as 'fighting back'.")]
    public float upwardResistThreshold = 3f;

    [Tooltip("Extra seconds subtracted from the remaining timer per second the player successfully pulls upward.")]
    public float timeReductionPerSecond = 2f;

    private float baseDownwardForce;
    private float elapsedTime;
    private bool wasEnabledLastFrame;
    private bool isRunning;

    void Start()
    {
        if (physicsCursorScript == null) physicsCursorScript = GetComponent<FollowMousePhysics>();

        if (physicsCursorScript != null)
        {
            baseDownwardForce = physicsCursorScript.downwardForce;
            wasEnabledLastFrame = physicsCursorScript.enabled;
        }
    }

    void Update()
    {
        if (physicsCursorScript == null) return;

        // Detect the moment the mini-game switches on (enabled goes false -> true)
        if (physicsCursorScript.enabled && !wasEnabledLastFrame)
        {
            StartStruggle();
        }
        wasEnabledLastFrame = physicsCursorScript.enabled;

        if (!isRunning) return;

        float timeStep = Time.deltaTime;

        if (Mouse.current != null && Time.deltaTime > 0f)
        {
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();
            float upwardSpeed = mouseDelta.y / Time.deltaTime; // pixels/sec, positive = moving up
            if (upwardSpeed > upwardResistThreshold)
            {
                timeStep += timeReductionPerSecond * Time.deltaTime;
            }
        }

        elapsedTime += timeStep;

        float progress = struggleDuration > 0f ? Mathf.Clamp01(elapsedTime / struggleDuration) : 1f;
        physicsCursorScript.downwardForce = Mathf.Lerp(baseDownwardForce, baseDownwardForce * maxDownwardForceMultiplier, progress);

        if (elapsedTime >= struggleDuration)
        {
            elapsedTime = struggleDuration;
            FinishStruggle();
        }
    }

    private void StartStruggle()
    {
        isRunning = true;
        elapsedTime = 0f;
        // Capture whatever downwardForce is set to in the Inspector as the baseline
        baseDownwardForce = physicsCursorScript.downwardForce;

        if (soundPlayer != null) soundPlayer.PlaySound(11);
        else Debug.LogWarning("[StruggleTimerController] SoundPlayer not set - can't play start sound.");
    }

    private void FinishStruggle()
    {
        isRunning = false;

        if (soundPlayer != null) soundPlayer.PlaySound(12);
        else Debug.LogWarning("[StruggleTimerController] SoundPlayer not set - can't play end sound.");

        // Restore baseline force in case this GameObject gets re-enabled later
        physicsCursorScript.downwardForce = baseDownwardForce;

        if (normalCursorScript != null) normalCursorScript.enabled = true;
        else Debug.LogWarning("[StruggleTimerController] normalCursorScript not set - can't switch control back.");

        physicsCursorScript.enabled = false;
    }
}