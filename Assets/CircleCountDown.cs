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
    // 1. NEW: A slot for the sound you want to play when letting go of the click
    public AudioClip releaseSound; 
    private AudioSource audioSource;
    
    private SpriteRenderer cursorSpriteRenderer; 
    public bool isPlayerInRange = false;

    public void Start()
    {
        audioSource = GetComponent<AudioSource>();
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
                cursorSpriteRenderer.sprite = CurSorSprite[2];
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
                cursorSpriteRenderer.sprite = CurSorSprite[1]; 
                
                // 2. NEW: Play the release sound effect when letting go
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