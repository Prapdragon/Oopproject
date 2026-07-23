using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(AudioSource))]
public class Lockcursor : MonoBehaviour
{
    [Header("Target Setup")]
    [Tooltip("The GameObject that is trapped in the cage.")]
    public GameObject trappedObject;
    
    [Tooltip("Drag the movement script you want to disable here.")]
    public CursorReu movementScript; 

    [Header("Escape Mechanics")]
    [Tooltip("How many left-to-right directional changes are needed to break out.")]
    public int requiredShakes = 10;
    
    [Tooltip("How fast the mouse must be moving to count as a shake.")]
    public float mouseSpeedThreshold = 5f; 

    [Header("Visual Shake")]
    [Tooltip("How far the trapped object jumps left/right and randomly up/down.")]
    public float shakeIntensity = 0.5f;

    [Header("Sound")]
    public AudioClip shakeLeft;
    public AudioClip shakeRight;
    public AudioClip breakfree;
    
    private AudioSource audioSource;

    private int currentShakes = 0;
    private int lastDirection = 0; // 1 for right, -1 for left
    private Vector3 lockedPosition;
    private bool isTrapped = true;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        GameObject player = GameObject.FindWithTag("Player");
        trappedObject = player;
        movementScript = player.GetComponent<CursorReu>();
        
        if (movementScript != null)
        {
            movementScript.enabled = false;
        }

        if (trappedObject != null)
        {
            lockedPosition = trappedObject.transform.position;
        }
    }

    void Update()
    {
        if (!isTrapped || Mouse.current == null || trappedObject == null) return;

        // Smoothly pull the trapped object back to the center after every shake
        trappedObject.transform.position = Vector3.Lerp(trappedObject.transform.position, lockedPosition, Time.deltaTime * 10f);

        float deltaX = Mouse.current.delta.x.ReadValue();

        if (deltaX > mouseSpeedThreshold)
        {
            if (lastDirection == -1) RegisterShake(1);
            lastDirection = 1;
        }
        else if (deltaX < -mouseSpeedThreshold)
        {
            if (lastDirection == 1) RegisterShake(-1);
            lastDirection = -1;
        }
    }

    private void RegisterShake(int direction)
    {
        currentShakes++;

        if (direction == 1 && shakeRight != null)
        {
            audioSource.PlayOneShot(shakeRight);
        }
        else if (direction == -1 && shakeLeft != null)
        {
            audioSource.PlayOneShot(shakeLeft);
        }

        // UPDATE: Shake strictly left or right based on direction, with random Y axis
        Vector2 directionalOffset = new Vector2(
            direction * shakeIntensity, // Move left (-1 * intensity) or right (1 * intensity)
            Random.Range(-shakeIntensity, shakeIntensity) // Random up/down jitter
        );
        
        trappedObject.transform.position = lockedPosition + (Vector3)directionalOffset;

        if (currentShakes >= requiredShakes)
        {
            BreakFree();
        }
    }

    private void BreakFree()
    {
        isTrapped = false;

        if (movementScript != null)
        {
            movementScript.enabled = true;
        }

        trappedObject.transform.position = lockedPosition;

        if (breakfree != null)
        {
            AudioSource.PlayClipAtPoint(breakfree, Camera.main.transform.position);
        }

        Destroy(gameObject);
    }
}