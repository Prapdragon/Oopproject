using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class CircleCountDown : MonoBehaviour
{
    public float MaxCountDown = 100f;
    public float CurrentCount;
    public TextMeshProUGUI CountDownDisplay;
    public Sprite[] CurSorSprite;
    
    // 1. FIXED TYPO: Changed SpiteRenderer to SpriteRenderer
    public SpriteRenderer playersprite; 
    
    // Flag to check if the player is currently in the trigger
    public bool isPlayerInRange = false;

    public void Start()
    {
        ResetCount();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = true;
            // 2. FIXED ASSIGNMENT: Added .sprite 
            playersprite.sprite = CurSorSprite[1]; 
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
            // 2. FIXED ASSIGNMENT: Added .sprite 
            playersprite.sprite = CurSorSprite[0]; 
        }
    }

    public void Update()
    {
        if (Mouse.current == null) return;

        bool isLeftClicked = Mouse.current.leftButton.wasPressedThisFrame;
        // Check if they let go of the mouse so we can reset the visual
        bool isLeftReleased = Mouse.current.leftButton.wasReleasedThisFrame;

        if (isPlayerInRange)
        {
            if (isLeftClicked)
            {
                // 2. FIXED ASSIGNMENT: Added .sprite
                playersprite.sprite = CurSorSprite[2];
                Debug.Log("Left mouse button was clicked!");
                
                CurrentCount++; // Add to timer
                CurrentCount = Mathf.Clamp(CurrentCount, 0, MaxCountDown + 1);
            }
            // 3. NEW: Revert the sprite back to normal when letting go of the click
            else if (isLeftReleased) 
            {
                playersprite.sprite = CurSorSprite[1];
            }
        }

        // Count down over time
        if (CurrentCount > 0)
        {
            CurrentCount -= Time.deltaTime;
        }
        else
        {
            CurrentCount = 0; // Prevent going negative
        }

        // Display the number as a whole integer (Removed redundant text update from above)
        if (CountDownDisplay != null)
        {
            CountDownDisplay.text = Mathf.FloorToInt(CurrentCount).ToString();
        }
    }

    public void ResetCount()
    {
        CurrentCount = MaxCountDown;
    }
}