using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.InputSystem;

[RequireComponent(typeof(AudioSource))]
public class SkillCheckManager : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("The GameObject containing all the UI graphics (so we can easily hide/show it).")]
    public GameObject skillCheckUI;
    [Tooltip("The rotating needle/pointer.")]
    public RectTransform needle;
    [Tooltip("The Image for the Good zone (Must be Image Type: Filled, Radial 360)")]
    public Image goodZoneImage;
    [Tooltip("The Image for the Great zone (Must be Image Type: Filled, Radial 360)")]
    public Image greatZoneImage;

    [Header("Mechanic Settings")]
    [Tooltip("How fast the needle rotates in degrees per second.")]
    public float needleSpeed = 250f;
    [Tooltip("The total size of the acceptable 'Good' zone in degrees (e.g., 60).")]
    public float goodZoneSize = 60f;
    [Tooltip("The size of the perfect 'Great' zone in degrees (e.g., 15).")]
    public float greatZoneSize = 15f;
    [Tooltip("If true, the zone will appear in a random location every time it triggers.")]
    public bool randomizeZoneLocation = true;

    [Header("Audio")]
    public AudioClip warningSound;
    public AudioClip greatSound;
    public AudioClip goodSound;
    public AudioClip failSound;
    private AudioSource audioSource;

    [Header("Events (Hook these up to your penalty/reward scripts)")]
    public UnityEvent OnGreatSuccess;
    public UnityEvent OnGoodSuccess;
    public UnityEvent OnFail;

    // Internal state
    private bool isChecking = false;
    private float currentAngle = 0f;
    private float zoneStartAngle = 0f;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (skillCheckUI != null) skillCheckUI.SetActive(false);
    }

    /// <summary>
    /// Call this method from any other script to trigger a skill check.
    /// Example: FindObjectOfType<SkillCheckManager>().TriggerSkillCheck();
    /// </summary>
    public void TriggerSkillCheck()
    {
        if (isChecking) return;

        // Play the DBD style warning ping
        if (warningSound != null) audioSource.PlayOneShot(warningSound);

        // Randomize where the zone starts (from 45 degrees to 270 degrees so it doesn't spawn instantly at 0)
        if (randomizeZoneLocation)
        {
            zoneStartAngle = Random.Range(45f, 360f - goodZoneSize - 10f);
        }

        SetupUI();

        // Reset needle and state
        currentAngle = 0f;
        needle.localEulerAngles = Vector3.zero;
        skillCheckUI.SetActive(true);
        
        isChecking = true;
    }

    private void SetupUI()
    {
        if (goodZoneImage != null && greatZoneImage != null)
        {
            // Set the fill amounts based on our sizes (360 degrees total)
            goodZoneImage.fillAmount = goodZoneSize / 360f;
            greatZoneImage.fillAmount = greatZoneSize / 360f;

            // Rotate the zones to start at our random angle
            // Note: Z rotation goes negative for clockwise movement in Unity UI
            goodZoneImage.rectTransform.localEulerAngles = new Vector3(0, 0, -zoneStartAngle);
            greatZoneImage.rectTransform.localEulerAngles = new Vector3(0, 0, -zoneStartAngle);
        }
    }

    private void Update()
    {
        if (!isChecking) return;

        // 1. Rotate the needle clockwise
        currentAngle += needleSpeed * Time.deltaTime;
        needle.localEulerAngles = new Vector3(0, 0, -currentAngle);

        // 2. Check if the needle went all the way around without the player clicking (Automatic Fail)
        if (currentAngle >= 360f)
        {
            ResolveCheck(0); // 0 = fail
            return;
        }

        // 3. Listen for input (Spacebar OR Left Mouse Click)
        bool inputPressed = false;
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame) inputPressed = true;
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) inputPressed = true;

        if (inputPressed)
        {
            EvaluateHit();
        }
    }

    private void EvaluateHit()
    {
        // The Great zone is at the very beginning of the Good zone
        float greatEndAngle = zoneStartAngle + greatZoneSize;
        float goodEndAngle = zoneStartAngle + goodZoneSize;

        if (currentAngle >= zoneStartAngle && currentAngle <= greatEndAngle)
        {
            // Hit the Great Zone!
            ResolveCheck(2);
        }
        else if (currentAngle > greatEndAngle && currentAngle <= goodEndAngle)
        {
            // Hit the Good Zone!
            ResolveCheck(1);
        }
        else
        {
            // Missed the zone entirely
            ResolveCheck(0);
        }
    }

    private void ResolveCheck(int resultType)
    {
        isChecking = false;
        skillCheckUI.SetActive(false); // Hide the UI immediately

        if (resultType == 2)
        {
            if (greatSound != null) audioSource.PlayOneShot(greatSound);
            OnGreatSuccess.Invoke();
            Debug.Log("Skill Check: GREAT!");
        }
        else if (resultType == 1)
        {
            if (goodSound != null) audioSource.PlayOneShot(goodSound);
            OnGoodSuccess.Invoke();
            Debug.Log("Skill Check: GOOD");
        }
        else
        {
            if (failSound != null) audioSource.PlayOneShot(failSound);
            OnFail.Invoke();
            Debug.Log("Skill Check: FAILED");
        }
    }
}