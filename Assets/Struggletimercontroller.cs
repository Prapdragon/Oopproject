using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class StruggleTimerController : MonoBehaviour
{
    [Header("References")]
    public FollowMousePhysics physicsCursorScript;
    public CursorReu normalCursorScript;
    public SoundPlayer soundPlayer;

    [Header("Struggle Settings")]
    public float maxDownwardForceMultiplier = 3f;
    public int requiredClicks = 5;

    private int currentClicks = 0;
    private float baseDownwardForce;
    private bool wasEnabledLastFrame;

    private bool isRunning;
    private bool struggleFinished = false;
    private bool isCursorOverButton = false; // <-- ใช้คอยจำว่า Cursor แตะปุ่มอยู่ไหม

    public MiniGameController miniGameController;

    void Start()
    {
        if (physicsCursorScript == null) physicsCursorScript = GetComponent<FollowMousePhysics>();

        if (physicsCursorScript != null)
        {
            baseDownwardForce = physicsCursorScript.downwardForce;
            wasEnabledLastFrame = physicsCursorScript.enabled;
        }
    }

    void Update()
    {
        if (physicsCursorScript == null) return;

        if (physicsCursorScript.enabled && !wasEnabledLastFrame)
        {
            StartStruggle();
        }
        wasEnabledLastFrame = physicsCursorScript.enabled;

        if (!isRunning) return;

        float progress = requiredClicks > 0 ? Mathf.Clamp01((float)currentClicks / requiredClicks) : 1f;
        physicsCursorScript.downwardForce = Mathf.Lerp(baseDownwardForce, baseDownwardForce * maxDownwardForceMultiplier, progress);

        // เช็คแค่ว่ากดคลิกซ้าย + Physics Cursor กำลังแตะปุ่มอยู่ไหม
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (isCursorOverButton)
            {
                RegisterClick();
            }
            else
            {
                Debug.Log("คลิกไม่โดนปุ่ม (Physics Cursor อยู่คนละจุดกับปุ่ม)");
            }
        }
    }

    // --- เช็ค Physics Collision ตรงๆ ---
    private void OnTriggerEnter2D(Collider2D other)
    {
        // เช็คว่าชนกับปุ่มกด (ตั้ง Tag ปุ่มเป็น "Button" หรือเช็คชื่อก็นำได้)
        if (other.CompareTag("Button") || other.gameObject.name == "CircleCountDown")
        {
            isCursorOverButton = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Button") || other.gameObject.name == "CircleCountDown")
        {
            isCursorOverButton = false;
        }
    }

    private void RegisterClick()
    {
        currentClicks++;
        Debug.Log($"Struggle click {currentClicks}/{requiredClicks}");

        if (currentClicks >= requiredClicks)
        {
            FinishRhythmGame();
        }
    }

    private void StartStruggle()
    {
        struggleFinished = false;
        isRunning = false;
        currentClicks = 0;
        baseDownwardForce = physicsCursorScript.downwardForce;

        if (soundPlayer != null)
            StartCoroutine(WaitForLine11ThenStart());
        else
            isRunning = true;
    }

    private IEnumerator WaitForLine11ThenStart()
    {
        soundPlayer.PlaySound(11);
        AudioClip clip = (soundPlayer.sounds != null && soundPlayer.sounds.Length > 11) ? soundPlayer.sounds[11] : null;
        if (clip != null) yield return new WaitForSeconds(clip.length);
        isRunning = true;
    }

    public void FinishRhythmGame()
    {
        if (struggleFinished) return;

        struggleFinished = true;
        isRunning = false;

        if (soundPlayer != null) soundPlayer.PlaySound(12);

        physicsCursorScript.downwardForce = baseDownwardForce;

        if (normalCursorScript != null) normalCursorScript.enabled = true;
        physicsCursorScript.enabled = false;

        if (miniGameController != null) miniGameController.MiniGame1Completed();
    }
}
