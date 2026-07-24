using System.Collections;
using UnityEngine;

public class MiniGameController : MonoBehaviour
{
    [Header("Mini Game 2 - Cage")]
    public GameObject cagePrefab;
    public Transform cursorTransform;

    [Header("Mini Game 3 - Maze")]
    public GameObject maze;
    public MazeExitButton mazeExitButton;

    [Header("Button Collider (Optional / Not Used for Maze)")]
    public Collider2D buttonCollider;

    [Header("Random Voice")]
    public SoundPlayer soundPlayer;
    public float minDelay = 3f;
    public float maxDelay = 5f;
    public int firstSoundIndex = 13;
    public int lastSoundIndex = 22;

    [Header("Break Timing")]
    public float breakTimeBeforeCage = 15f;
    public float breakTimeBeforeMaze = 15f;
    public float breakTimeAfterMaze = 15f;

    private bool miniGameRunning = false;

    // ---------- MINI GAME 1 → 2 ----------

    public void MiniGame1Completed()
    {
        if (miniGameRunning) return;
        miniGameRunning = true;
        StartCoroutine(BreakRoutine(breakTimeBeforeCage, StartMiniGame2));
    }

    private void StartMiniGame2()
    {
        // ปิดปุ่มเฉพาะช่วงกรง (Cage) ครอบ
        if (buttonCollider != null) buttonCollider.enabled = false;

        if (cagePrefab != null && cursorTransform != null)
        {
            GameObject spawnedCage = Instantiate(cagePrefab, cursorTransform.position, Quaternion.identity);
            StartCoroutine(WaitUntilCageDestroyed(spawnedCage));
        }

        miniGameRunning = false;
    }

    private IEnumerator WaitUntilCageDestroyed(GameObject cageInstance)
    {
        while (cageInstance != null)
        {
            yield return null;
        }

        MiniGame2Completed();
    }

    public void MiniGame2Completed()
    {
        // กรงแตก -> คืนค่าเปิด Collider ปุ่ม
        if (buttonCollider != null) buttonCollider.enabled = true;

        if (miniGameRunning) return;
        miniGameRunning = true;
        StartCoroutine(BreakRoutine(breakTimeBeforeMaze, StartMiniGame3));
    }

    // ---------- MINI GAME 3 (MAZE) ----------

    private void StartMiniGame3()
    {
        // [ปลดออกแล้ว] ไม่มีการสั่ง buttonCollider.enabled = false ในช่วง Maze อีกต่อไป

        // เปิด Maze และเปิดใช้งานปุ่มกดตรงกลาง
        if (maze != null)
        {
            maze.SetActive(true);
            if (mazeExitButton != null) mazeExitButton.ActivateButton();
        }

        miniGameRunning = false;
    }

    public void MiniGame3Completed()
    {
        Debug.Log("Mini Game 3 Complete");

        if (!miniGameRunning)
        {
            miniGameRunning = true;
            StartCoroutine(BreakRoutine(breakTimeAfterMaze, () => {
                Debug.Log("จบช่วงพักหลัง Mini Game 3 เรียบร้อย");
                miniGameRunning = false;
            }));
        }
    }

    // ---------- SHARED HELPERS ----------

    private IEnumerator BreakRoutine(float duration, System.Action onComplete)
    {
        float remainingTime = duration;

        while (remainingTime > 5f)
        {
            float waitTime = Random.Range(minDelay, maxDelay);
            if (remainingTime - waitTime < 5f) break;

            yield return new WaitForSeconds(waitTime);
            remainingTime -= waitTime;

            if (soundPlayer != null)
            {
                int randomIndex = Random.Range(firstSoundIndex, lastSoundIndex + 1);
                AudioClip clip = soundPlayer.sounds[randomIndex];

                if (clip != null)
                {
                    soundPlayer.PlaySound(randomIndex);
                    yield return new WaitForSeconds(clip.length);
                    remainingTime -= clip.length;
                }
            }
        }

        if (remainingTime > 0)
            yield return new WaitForSeconds(remainingTime);

        onComplete?.Invoke();
    }
}