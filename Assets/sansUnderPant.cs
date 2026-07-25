using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
public class SansCursorMiniGame : MonoBehaviour
{
    [Header("Script References")]
    public CircleCountDown buttonScript;
    
    [Header("Mini-Game Settings")]
    public int clicksToTrigger = 5;
    private int currentClicks = 0;

    [Header("Throw Mechanics")]
    public float throwSpeed = 40f;
    public float slamStunDuration = 0.5f;
    public float wallHitRadius = 0.5f;

    [Header("Juice & Undertale FX")]
    public Color blueSoulColor = new Color(0f, 0.4f, 1f); 
    public AudioClip warningDingSound; 
    public AudioClip wallSlamSound; 
    public float screenShakeIntensity = 0.5f;
    public float screenShakeDuration = 0.15f;

    private AudioSource audioSource;
    private GameObject cursorObject;
    private SpriteRenderer cursorSprite;
    private Camera mainCamera;

    public static bool IsCursorBeingThrown = false; 

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        mainCamera = Camera.main;
    }

    void Update()
    {
        if (Mouse.current == null || buttonScript == null) return;

        if (cursorObject == null)
        {
            cursorObject = GameObject.FindGameObjectWithTag("Player");
            if (cursorObject != null)
                cursorSprite = cursorObject.GetComponent<SpriteRenderer>();
        }

        if (IsCursorBeingThrown) return;

        if (Mouse.current.leftButton.wasPressedThisFrame && buttonScript.isPlayerInRange)
        {
            currentClicks++;

            if (currentClicks >= clicksToTrigger)
            {
                currentClicks = 0; 
                StartCoroutine(ThrowCursorRoutine());
            }
        }
    }

    private IEnumerator ThrowCursorRoutine()
    {
        if (cursorObject == null || mainCamera == null) yield break;

        IsCursorBeingThrown = true;

        // 2. WARNING PHASE 
        Color originalColor = Color.white;
        if (cursorSprite != null) 
        {
            originalColor = cursorSprite.color;
            cursorSprite.color = blueSoulColor;
        }
        
        if (warningDingSound != null) 
            audioSource.PlayOneShot(warningDingSound);

        yield return new WaitForSeconds(0.25f);

        // 3. PICK DIRECTION
        Vector3[] directions = { Vector3.up, Vector3.down, Vector3.left, Vector3.right };
        Vector3 throwDir = directions[Random.Range(0, directions.Length)];

        // 4. THE THROW
        bool hitWall = false;
        while (!hitWall)
        {
            // Move in-game cursor
            cursorObject.transform.position += throwDir * throwSpeed * Time.deltaTime;

            // FORCE THE OS MOUSE CURSOR TO FOLLOW THE GAME OBJECT
            WarpOSCursorToGameObject();

            // Physics check for the wall
            Collider2D[] hits = Physics2D.OverlapCircleAll(cursorObject.transform.position, wallHitRadius);
            foreach (Collider2D hit in hits)
            {
                if (hit.CompareTag("Wall"))
                {
                    hitWall = true;
                    break;
                }
            }
            yield return null; 
        }

        // 5. THE SLAM
        if (wallSlamSound != null) 
            audioSource.PlayOneShot(wallSlamSound);
        
        StartCoroutine(ScreenShake());

        // 6. THE STUN (Loop to keep the mouse pinned against the wall)
        float stunTimer = 0f;
        while (stunTimer < slamStunDuration)
        {
            stunTimer += Time.deltaTime;
            
            // Continually force the physical mouse back to the wall if the player tries to fight it
            WarpOSCursorToGameObject();
            
            yield return null;
        }

        // 7. RETURN CONTROL
        if (cursorSprite != null) 
            cursorSprite.color = originalColor; 
            
        IsCursorBeingThrown = false;
    }

    // Converts the GameObject's world position to Screen Pixels and moves the physical mouse there
    private void WarpOSCursorToGameObject()
    {
        if (Mouse.current != null)
        {
            Vector3 screenPosition = mainCamera.WorldToScreenPoint(cursorObject.transform.position);
            Mouse.current.WarpCursorPosition(new Vector2(screenPosition.x, screenPosition.y));
        }
    }

    private IEnumerator ScreenShake()
    {
        Vector3 originalCamPos = mainCamera.transform.position;
        float elapsed = 0f;

        while (elapsed < screenShakeDuration)
        {
            Vector2 shake = Random.insideUnitCircle * screenShakeIntensity;
            mainCamera.transform.position = new Vector3(originalCamPos.x + shake.x, originalCamPos.y + shake.y, originalCamPos.z);
            elapsed += Time.deltaTime;
            yield return null;
        }

        mainCamera.transform.position = originalCamPos;
    }
}