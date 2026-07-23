using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class CircleCountDown : MonoBehaviour
{
    public float MaxCountDown = 100f;
    public float CurrentCount;
    public TextMeshProUGUI CountDownDisplay;
    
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
            // Add your effect here
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
        }
    }

    public void Update()
    {
        // Check if the mouse exists and the left button was clicked this frame
        bool isLeftClicked = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;

        // Check for click and player presence using our new variable
        if (isPlayerInRange && isLeftClicked)
        {
            Debug.Log("Left mouse button was clicked!");
            CurrentCount++; // Add to timer
            
            // NEW: Clamp the count so it stays between 0 and MaxCountDown
            CurrentCount = Mathf.Clamp(CurrentCount, 0, MaxCountDown+1);
            
            CountDownDisplay.text = Mathf.FloorToInt(CurrentCount).ToString();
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

        // Display the number as a whole integer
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