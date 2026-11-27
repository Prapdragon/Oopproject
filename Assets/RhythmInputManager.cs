using UnityEngine;
using UnityEngine.InputSystem;

public class RhythmInputManager : MonoBehaviour
{
    [Header("References")]
    public StruggleTimerController struggleController;

    [Header("Rhythm Settings")]
    [Tooltip("จำนวนครั้งที่ต้องกดสำเร็จ")]
    public int requiredSuccesses = 5;

    [Tooltip("เวลาห่างระหว่างจังหวะ")]
    public float beatInterval = 1.2f;

    [Tooltip("ระยะเวลาที่กดแล้วถือว่าตรงจังหวะ")]
    public float hitWindow = 0.25f;

    private float nextBeatTime;
    private int successCount;
    private bool isRunning;
    private bool gameCompleted = false;

    void Start()
    {
        nextBeatTime = Time.time + beatInterval;
    }

    void Update()
    {
        if (!isRunning)
            return;

        if (Time.time >= nextBeatTime)
        {
            nextBeatTime += beatInterval;
        }

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            CheckHit();
        }
    }

    public void StartRhythmGame()
    {
        successCount = 0;
        gameCompleted = false;
        nextBeatTime = Time.time + beatInterval;
        isRunning = true;

        Debug.Log("Rhythm Mini Game Started");
    }

    private void CheckHit()
    {
        float error = Mathf.Abs(Time.time - nextBeatTime);

        if (error <= hitWindow)
        {
            successCount++;

            Debug.Log("Perfect! " + successCount + "/" + requiredSuccesses);

            if (successCount >= requiredSuccesses)
            {
                CompleteMiniGame();
            }
        }
        else
        {
            Debug.Log("Miss");
        }
    }

    private void CompleteMiniGame()
    {
        if (gameCompleted) return;

        gameCompleted = true;
        isRunning = false;

        Debug.Log("Gravity Cleared!");

        if (struggleController != null)
        {
            struggleController.FinishRhythmGame();
        }
    }
}