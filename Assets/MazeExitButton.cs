using UnityEngine;
using UnityEngine.InputSystem;

public class MazeExitButton : MonoBehaviour
{
    [Header("References")]
    public ObjectSlider mazeSlider;
    public MiniGameController miniGameController;

    [Header("Click Settings")]
    public int requiredClicks = 5;

    private int currentClicks = 0;
    private bool isHovering = false;
    private bool isButtonActive = false;

    // เก็บตำแหน่งเดิมของ Maze ก่อนสไลด์ลงมา
    private Vector3 originalMazePosition;

    private void Awake()
    {
        if (mazeSlider != null)
        {
            // บันทึกตำแหน่งตั้งต้นของ Maze ไว้
            originalMazePosition = mazeSlider.transform.position;
        }
    }

    public void ActivateButton()
    {
        isButtonActive = true;
        currentClicks = 0;
        isHovering = false;
    }

    public void DeactivateButton()
    {
        isButtonActive = false;
        currentClicks = 0;
        isHovering = false;
    }

    private void Update()
    {
        if (!isButtonActive) return;

        bool isLeftClicked = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;

        if (isHovering && isLeftClicked)
        {
            currentClicks++;
            Debug.Log($"[MazeExitButton] Clicked: {currentClicks}/{requiredClicks}");

            if (currentClicks >= requiredClicks)
            {
                CompleteMaze();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.name == "Cursor" || other.GetComponent<StruggleTimerController>() != null)
        {
            isHovering = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.name == "Cursor" || other.GetComponent<StruggleTimerController>() != null)
        {
            isHovering = false;
        }
    }

    private void CompleteMaze()
    {
        DeactivateButton();

        // 1. สั่งให้ Maze สไลด์กลับไปที่ตำแหน่งเดิมก่อนลงมา
        if (mazeSlider != null)
        {
            mazeSlider.SlideTo(originalMazePosition);
        }

        // 2. ส่งสัญญาณจบ Mini Game 3
        if (miniGameController != null)
        {
            miniGameController.MiniGame3Completed();
        }
    }
}