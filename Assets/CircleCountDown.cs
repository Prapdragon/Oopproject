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
    public Vector2 textPressOffset = new Vector2(0f, -5f);
    
    private RectTransform textRectTransform;
    private Vector2 originalTextPosition;

    [Header("Button Movement Settings")]
    public bool buttonmovement = false;
    public int clicksToMove = 5;
    public Vector2 movementAreaSize = new Vector2(5f, 5f);
    public float moveSpeed = 10f;
    
    private int clickCounter = 0;
    private bool lastButtonMovementState;

    [Header("On Count Reaches Zero")]
    [Tooltip("ลาก GameObject ที่ต้องการให้เปิด (SetActive true) ตอนที่ CurrentCount <= 0 มาใส่ตรงนี้")]
    public GameObject objectToActivateOnZero;
    private bool hasTriggeredZero = false;

    // --- UPDATED: Made public so the Shuffle Manager can pause it ---
    [HideInInspector] public Vector3 originalButtonPosition;
    [HideInInspector] public Vector3 targetPosition; 
    [HideInInspector] public bool isSlidingExternally = false;

    public void Start()
    {
        audioSource = GetComponent<AudioSource>();
        thisSpriteRenderer = this.gameObject.GetComponent<SpriteRenderer>();
        
        if (CountDownDisplay != null)
        {
            textRectTransform = CountDownDisplay.rectTransform;
            originalTextPosition = textRectTransform.anchoredPosition;
        }

        originalButtonPosition = transform.position;
        targetPosition = originalButtonPosition; 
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

            thisSpriteRenderer.sprite = ButtonSprite[0];
            if (textRectTransform != null)
            {
                textRectTransform.anchoredPosition = originalTextPosition;
            }
        }
    }

    public void Update()
    {
        // --- UPDATED: Only do our internal movement if not being shuffled ---
        if (!isSlidingExternally && transform.position != targetPosition)
        {
            transform.position = Vector3.Lerp(transform.position, targetPosition, moveSpeed * Time.deltaTime);
        }

        if (buttonmovement != lastButtonMovementState)
        {
            if (!buttonmovement)
            {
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

                if (buttonmovement)
                {
                    clickCounter++;
                    if (clickCounter >= clicksToMove)
                    {
                        clickCounter = 0; 
                        float randomX = originalButtonPosition.x + Random.Range(-movementAreaSize.x / 2f, movementAreaSize.x / 2f);
                        float randomY = originalButtonPosition.y + Random.Range(-movementAreaSize.y / 2f, movementAreaSize.y / 2f);
                        targetPosition = new Vector3(randomX, randomY, originalButtonPosition.z);
                    }
                }
            }
            else if (isLeftReleased && cursorSpriteRenderer != null)
            {
                thisSpriteRenderer.sprite = ButtonSprite[0];
                cursorSpriteRenderer.sprite = CurSorSprite[1]; 
                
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

        // ตัวเลขน้อยกว่าเท่ากับ 0 -> เปิด GameObject ที่กำหนด (แค่ครั้งแรกที่ถึง 0 เท่านั้น)
        if (CurrentCount <= 0f && !hasTriggeredZero)
        {
            hasTriggeredZero = true;
            if (objectToActivateOnZero != null)
            {
                objectToActivateOnZero.SetActive(true);
            }
        }
        else if (CurrentCount > 0f && hasTriggeredZero)
        {
            // ถ้าตัวเลขกลับมามากกว่า 0 อีก (เช่นถูกกดเพิ่ม) ให้รีเซ็ต flag ไว้
            // เผื่อ CurrentCount ตกลงไปแตะ 0 อีกครั้งในอนาคต จะ trigger ซ้ำได้
            hasTriggeredZero = false;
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

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 center = Application.isPlaying ? originalButtonPosition : transform.position;
        Gizmos.DrawWireCube(center, new Vector3(movementAreaSize.x, movementAreaSize.y, 0f));
    }

    public void MinusTime()
    {
        CurrentCount     -=10;
    }
}