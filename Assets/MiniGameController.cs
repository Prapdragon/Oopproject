using System.Collections;
using UnityEngine;

public class MiniGameController : MonoBehaviour
{
    [Header("Mini Game 2")]
    public GameObject cagePrefab;
    public Transform cursorTransform;
    public float breakTime = 15f;

    [Header("Button To Disable")]
    [Tooltip("ลาก Collider2D ของปุ่มกด (เช่น วัตถุ CircleCountDown) มาใส่ที่นี่")]
    public Collider2D buttonCollider;

    [Header("Random Voice")]
    public SoundPlayer soundPlayer;
    public float minDelay = 3f;
    public float maxDelay = 5f;
    public int firstSoundIndex = 13;
    public int lastSoundIndex = 22;

    private bool miniGameRunning = false;

    public void MiniGame1Completed()
    {
        Debug.Log("MiniGame1Completed Called");

        if (miniGameRunning) return;

        miniGameRunning = true;
        StartCoroutine(BreakRoutine());
        StartCoroutine(DebugBreakCountdown(breakTime));
    }

    private IEnumerator DebugBreakCountdown(float duration)
    {
        float remaining = duration;
        while (remaining > 0f)
        {
            Debug.Log($"[Break Countdown] เหลืออีก {Mathf.CeilToInt(remaining)} วิ ก่อนเริ่ม Mini Game 2");
            yield return new WaitForSeconds(1f);
            remaining -= 1f;
        }
        Debug.Log("[Break Countdown] หมดเวลาพักแล้ว");
    }

    private IEnumerator BreakRoutine()
    {
        float remainingTime = breakTime;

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

        StartMiniGame2();
    }

    private void StartMiniGame2()
    {
        // 🔒 1. ปิด Collider ของปุ่มชั่วคราว
        if (buttonCollider != null)
        {
            buttonCollider.enabled = false;
        }

        if (cagePrefab != null && cursorTransform != null)
        {
            // สร้างกรงขึ้นมา และเก็บตัวแปร instance ไว้
            GameObject spawnedCage = Instantiate(cagePrefab, cursorTransform.position, Quaternion.identity);

            // 🕵️ 2. ให้ Coroutine คอยเฝ้ากรงตัวนี้ไว้
            StartCoroutine(WaitUntilCageDestroyed(spawnedCage));
        }
        else
        {
            Debug.LogWarning("MiniGameController : cagePrefab หรือ cursorTransform ยังไม่ได้ assign.");
        }

        miniGameRunning = false;
    }

    // Coroutine เฝ้าเช็คว่ากรงโดน Destroy ไปหรือยัง
    private IEnumerator WaitUntilCageDestroyed(GameObject cageInstance)
    {
        // วนลูปรอจนกว่า cageInstance จะกลายเป็น null (ถูก Destroy)
        while (cageInstance != null)
        {
            yield return null; // รอเฟรมถัดไป
        }

        // 🔓 3. พอกรงถูกทำลายแล้ว สั่งเปิด Collider ปุ่มกลับมาทันที!
        if (buttonCollider != null)
        {
            buttonCollider.enabled = true;
            Debug.Log("[MiniGameController] กรงถูกทำลายแล้ว - เปิดปุ่มให้คลิกได้ตามปกติ");
        }

        MiniGame2Completed();
    }

    public void MiniGame2Completed()
    {
        Debug.Log("Mini Game 2 Complete");
    }
}