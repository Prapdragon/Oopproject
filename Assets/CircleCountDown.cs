using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

[RequireComponent(typeof(AudioSource))]
public class CircleCountDown : MonoBehaviour
{
    public float MaxCountDown = 100f;
    public float CurrentCount;
    public TextMeshProUGUI CountDownDisplay;
    public Sprite[] CurSorSprite;
    
    [Header("Audio Settings")]
    public AudioClip clickSound;
    public AudioClip releaseSound; 
    private AudioSource audioSource;
    
    private SpriteRenderer cursorSpriteRenderer; 
    public bool isPlayerInRange = false;
    private SpriteRenderer thisSpriteRenderer; 
    public Sprite[] ButtonSprite;

    [Header("UI Movement Settings")]
    [Tooltip("How much the text moves when the button is pressed (usually negative Y).")]
    public Vector2 textPressOffset = new Vector2(0f, -5f);
    
    private RectTransform textRectTransform;
    private Vector2 originalTextPosition;

    // --- UPDATED: Smooth Random Movement Variables ---
    [Header("Button Movement Settings")]
    public bool buttonmovement = false;
    [Tooltip("How many clicks before the button moves to a new position?")]
    public int clicksToMove = 5;
    [Tooltip("The width and height of the square area the button can jump around in.")]
    public Vector2 movementAreaSize = new Vector2(5f, 5f);
    [Tooltip("How fast the button smoothly moves to its new position.")]
    public float moveSpeed = 10f;
    
    private int clickCounter = 0;
    private Vector3 originalButtonPosition;
    private Vector3 targetPosition; // NEW: Keeps track of where the button is trying to go
    private bool lastButtonMovementState;

    public void Start()
    {
        audioSource = GetComponent<AudioSource>();
        thisSpriteRenderer = this.gameObject.GetComponent<SpriteRenderer>();
        
        // Grab the RectTransform from your text and save its starting position
        if (CountDownDisplay != null)
        {
            textRectTransform = CountDownDisplay.rectTransform;
            originalTextPosition = textRectTransform.anchoredPosition;
        }

        // Save the original position of the button so it can return to the middle
        originalButtonPosition = transform.position;
        targetPosition = originalButtonPosition; // Initialize target to starting point
        lastButtonMovementState = buttonmovement;

        ResetCount();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = true;
            cursorSpriteRenderer = other.GetComponent<SpriteRenderer>();
            
            if (cursorSpriteRenderer != null)
            {
                cursorSpriteRenderer.sprite = CurSorSprite[1];
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
            
            if (cursorSpriteRenderer != null)
            {
                cursorSpriteRenderer.sprite = CurSorSprite[0];
            }
            cursorSpriteRenderer = null;

            // Reset the button and text position in case they drag the mouse out of the zone while clicking
            thisSpriteRenderer.sprite = ButtonSprite[0];
            if (textRectTransform != null)
            {
                textRectTransform.anchoredPosition = originalTextPosition;
            }
        }
    }

    public void Update()
    {
        // --- NEW: Smoothly move the button towards the target position every frame ---
        if (transform.position != targetPosition)
        {
            // Vector3.Lerp creates a nice ease-out smoothing effect
            transform.position = Vector3.Lerp(transform.position, targetPosition, moveSpeed * Time.deltaTime);
        }

        // Check if the buttonmovement boolean was toggled off this frame
        if (buttonmovement != lastButtonMovementState)
        {
            if (!buttonmovement)
            {
                // Set the target back to the middle (original position) so it moves back smoothly
                targetPosition = originalButtonPosition;
                clickCounter = 0;
            }
            lastButtonMovementState = buttonmovement;
        }

        if (Mouse.current == null) return;

        bool isLeftClicked = Mouse.current.leftButton.wasPressedThisFrame;
        bool isLeftReleased = Mouse.current.leftButton.wasReleasedThisFrame;

        if (isPlayerInRange)
        {
            if (isLeftClicked && cursorSpriteRenderer != null)
            {
                thisSpriteRenderer.sprite = ButtonSprite[1];
                cursorSpriteRenderer.sprite = CurSorSprite[2];
                
                // Push the text down when clicked
                if (textRectTransform != null)
                {
                    textRectTransform.anchoredPosition = originalTextPosition + textPressOffset;
                }

                if (clickSound != null)
                {
                    audioSource.PlayOneShot(clickSound);
                }
                
                CurrentCount++; 
                CurrentCount = Mathf.Clamp(CurrentCount, 0, MaxCountDown + 1);

                // --- UPDATED: Update the target position instead of teleporting ---
                if (buttonmovement)
                {
                    clickCounter++;
                    if (clickCounter >= clicksToMove)
                    {
                        clickCounter = 0; // Reset counter
                        
                        // Calculate a random X and Y within the boundaries of the square
                        float randomX = originalButtonPosition.x + Random.Range(-movementAreaSize.x / 2f, movementAreaSize.x / 2f);
                        float randomY = originalButtonPosition.y + Random.Range(-movementAreaSize.y / 2f, movementAreaSize.y / 2f);
                        
                        // Set the new target position for the button to smoothly travel towards
                        targetPosition = new Vector3(randomX, randomY, originalButtonPosition.z);
                    }
                }
            }
            else if (isLeftReleased && cursorSpriteRenderer != null)
            {
                thisSpriteRenderer.sprite = ButtonSprite[0];
                cursorSpriteRenderer.sprite = CurSorSprite[1]; 
                
                // Pull the text back to its original position when released
                if (textRectTransform != null)
                {
                    textRectTransform.anchoredPosition = originalTextPosition;
                }
                
                if (releaseSound != null)
                {
                    audioSource.PlayOneShot(releaseSound);
                }
            }
        }

        if (CurrentCount > 0)
        {
            CurrentCount -= Time.deltaTime;
        }
        else
        {
            CurrentCount = 0;
        }

        if (CountDownDisplay != null)
        {
            CountDownDisplay.text = Mathf.FloorToInt(CurrentCount).ToString();
        }
    }

    public void ResetCount()
    {
        CurrentCount = MaxCountDown;
    }

    // Draws a visual box in the Scene View to help you size the area
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        // Draw the square around the original position if playing, or current position if in editor
        Vector3 center = Application.isPlaying ? originalButtonPosition : transform.position;
        Gizmos.DrawWireCube(center, new Vector3(movementAreaSize.x, movementAreaSize.y, 0f));
    }

    public void minustime()
    {
        CurrentCount -= 10;
    }
}