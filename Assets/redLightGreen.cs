using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem; // <--- Added this to allow checking for mouse clicks

[RequireComponent(typeof(AudioSource))]
public class SimpleRedLightGreenLight : MonoBehaviour
{
    [Header("Tracking Settings")]
    [Tooltip("The GameObject you want to watch for movement during Red Light.")]
    public GameObject objectToTrack;
    [Tooltip("How much distance the object can move before triggering the penalty.")]
    public float movementThreshold = 0.05f;
    [Tooltip("Check this if you want left-clicking the mouse to also trigger the penalty.")]
    public bool punishMouseClicks = true;

    [Header("Audio")]
    public AudioClip greenLightMusic;
    private AudioSource audioSource;

    [Header("Timing")]
    [Tooltip("How many seconds the Green Light lasts.")]
    public float greenLightTime = 4f;
    [Tooltip("How many seconds the Red Light lasts.")]
    public float redLightTime = 3f;

    [Header("Penalty Settings")]
    [Tooltip("How long to wait (in seconds) before the player can be punished again.")]
    public float penaltyCooldown = 1f;
    private float currentCooldown = 0f; // Tracks the remaining cooldown time

    [Header("Events")]
    [Tooltip("Add your functions here just like an OnClick event on a UI Button.")]
    public UnityEvent onMovementDetectedEvent;

    // Private variables to manage state
    private bool isRedLight = false;
    private Vector3 lastPosition;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.loop = true;
    }

    // This runs automatically every time the GameObject is set active
    private void OnEnable()
    {
        currentCooldown = 0f; // Reset cooldown when the game starts
        StartCoroutine(LightCycle());
    }

    // This stops the cycle if the GameObject is turned off
    private void OnDisable()
    {
        StopAllCoroutines();
    }

    private void Update()
    {
        // 1. Always tick down the cooldown timer if it's greater than zero
        if (currentCooldown > 0f)
        {
            currentCooldown -= Time.deltaTime;
        }

        // 2. Only check for rule-breaking if it's Red Light
        if (isRedLight)
        {
            bool ruleBrokenThisFrame = false;

            // --- NEW: Check for mouse clicks ---
            if (punishMouseClicks && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                ruleBrokenThisFrame = true;
            }

            // --- Check for physical movement ---
            if (objectToTrack != null)
            {
                // Calculate how far the object has moved since the last frame
                float distanceMoved = Vector3.Distance(objectToTrack.transform.position, lastPosition);

                if (distanceMoved > movementThreshold)
                {
                    ruleBrokenThisFrame = true;
                }

                // Always update the last known position so we only detect new movement
                lastPosition = objectToTrack.transform.position;
            }

            // 3. Trigger penalty ONLY if a rule was broken AND the cooldown is finished
            if (ruleBrokenThisFrame && currentCooldown <= 0f)
            {
                OnMovementDetected();
            }
        }
    }

    private IEnumerator LightCycle()
    {
        while (true)
        {
            // =========================
            //       GREEN LIGHT
            // =========================
            isRedLight = false;
            
            if (greenLightMusic != null)
            {
                audioSource.clip = greenLightMusic;
                if (!audioSource.isPlaying) audioSource.Play();
            }

            yield return new WaitForSeconds(greenLightTime);


            // =========================
            //        RED LIGHT
            // =========================
            isRedLight = true;
            audioSource.Pause(); // Stop the music

            // Record the object's exact position right as the Red Light starts
            if (objectToTrack != null)
            {
                lastPosition = objectToTrack.transform.position;
            }

            yield return new WaitForSeconds(redLightTime);
        }
    }

    private void OnMovementDetected()
    {
        // Reset the cooldown timer so they don't get hit again immediately
        currentCooldown = penaltyCooldown;

        // Fire off any functions assigned in the Unity Inspector!
        onMovementDetectedEvent.Invoke();
        
        Debug.Log("Rule broken! Unity Event triggered.");
    }
}