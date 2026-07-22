using UnityEngine;
using TMPro;

public class CircleCountDown : MonoBehaviour
{
    public float MaxCountDown = 100f;
    public float CurrentCount;
    public TextMeshProUGUI CountDownDisplay;
    
    // Flag to check if the player is currently in the trigger
    private bool isPlayerInRange = false;

    public void Start()
    {
        ResetCount();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = true;
            // Add your effect here
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
        }
    }

    public void Update()
    {
        // Check for click and player presence
        if (isPlayerInRange && Input.GetMouseButtonDown(0))
        {
            Debug.Log("Left mouse button was clicked!");
            CurrentCount++; // Add to timer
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