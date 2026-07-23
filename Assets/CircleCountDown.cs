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

    // 1. NEW: Variables to handle the UI text movement
    [Header("UI Movement Settings")]
    [Tooltip("How much the text moves when the button is pressed (usually negative Y).")]
    public Vector2 textPressOffset = new Vector2(0f, -5f);
    
    private RectTransform textRectTransform;
    private Vector2 originalTextPosition;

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

            // NEW: Reset the button and text position in case they drag the mouse out of the zone while clicking
            thisSpriteRenderer.sprite = ButtonSprite[0];
            if (textRectTransform != null)
            {
                textRectTransform.anchoredPosition = originalTextPosition;
            }
        }
    }

    public void Update()
    {
        if (Mouse.current == null) return;

        bool isLeftClicked = Mouse.current.leftButton.wasPressedThisFrame;
        bool isLeftReleased = Mouse.current.leftButton.wasReleasedThisFrame;

        if (isPlayerInRange)
        {
            if (isLeftClicked && cursorSpriteRenderer != null)
            {
                thisSpriteRenderer.sprite = ButtonSprite[1];
                cursorSpriteRenderer.sprite = CurSorSprite[2];
                
                // 2. NEW: Push the text down when clicked
                if (textRectTransform != null)
                {
                    textRectTransform.anchoredPosition = originalTextPosition + textPressOffset;
                }

                Debug.Log("Left mouse button was clicked!");
                
                if (clickSound != null)
                {
                    audioSource.PlayOneShot(clickSound);
                }
                
                CurrentCount++; 
                CurrentCount = Mathf.Clamp(CurrentCount, 0, MaxCountDown + 1);
            }
            else if (isLeftReleased && cursorSpriteRenderer != null)
            {
                thisSpriteRenderer.sprite = ButtonSprite[0];
                cursorSpriteRenderer.sprite = CurSorSprite[1]; 
                
                // 3. NEW: Pull the text back to its original position when released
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
}