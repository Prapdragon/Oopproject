using UnityEngine;
using UnityEngine.InputSystem;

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
    [Tooltip("How violently the trapped object shakes when you move the mouse.")]
    public float shakeIntensity = 0.5f;

    private int currentShakes = 0;
    private int lastDirection = 0; // 1 for right, -1 for left
    private Vector3 lockedPosition;
    private bool isTrapped = true;

    void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");
        trappedObject = player;
        movementScript = player.GetComponent<CursorReu>();
        // 1. Disable the movement script immediately
        if (movementScript != null)
        {
            movementScript.enabled = false;
        }

        // 2. Lock in the position so the object doesn't drift away while shaking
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

        // Read how far the mouse moved horizontally this frame
        float deltaX = Mouse.current.delta.x.ReadValue();

        // Moving right rapidly
        if (deltaX > mouseSpeedThreshold)
        {
            // If the last movement was left, this is a change in direction (a shake)
            if (lastDirection == -1) RegisterShake();
            
            lastDirection = 1;
        }
        // Moving left rapidly
        else if (deltaX < -mouseSpeedThreshold)
        {
            // If the last movement was right, this is a change in direction
            if (lastDirection == 1) RegisterShake();
            
            lastDirection = -1;
        }
    }

    private void RegisterShake()
    {
        currentShakes++;

        // Apply a random positional jitter to visually shake the object
        Vector2 randomOffset = new Vector2(
            Random.Range(-shakeIntensity, shakeIntensity), 
            Random.Range(-shakeIntensity, shakeIntensity)
        );
        trappedObject.transform.position = lockedPosition + (Vector3)randomOffset;

        // Check if we hit the required amount to break out
        if (currentShakes >= requiredShakes)
        {
            BreakFree();
        }
    }

    private void BreakFree()
    {
        isTrapped = false;

        // Re-enable the movement script
        if (movementScript != null)
        {
            movementScript.enabled = true;
        }

        // Snap perfectly back to the original spot
        trappedObject.transform.position = lockedPosition;

        // Destroy the cage itself so the player is free
        Destroy(gameObject);
    }
}