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

    [Header("Mini Game 4 - Flip (Sans Cursor Throw)")]
    [Tooltip("Drag the 'FuCKTHIS MINIGAME' GameObject here (the one holding SansCursorMiniGame). It should start DISABLED in the scene; this script will SetActive(true) it after the break following Mini Game 3.")]
    public GameObject flipMiniGameObject;
    [Tooltip("How long (seconds) Mini Game 4 stays active before it auto-ends.")]
    public float miniGame4Duration = 60f;
    [Tooltip("Break time (seconds) after Mini Game 4 ends, same style as the other breaks.")]
    public float breakTimeAfterFlip = 15f;

    [Header("Mini Game 5 - Button Move + Gravity")]
    [Tooltip("The CircleCountDown script - we'll flip its 'buttonmovement' bool on/off.")]
    public CircleCountDown circleCountDown;
    [Tooltip("Normal snap-to-mouse cursor script. Gets DISABLED for the duration of Mini Game 5.")]
    public CursorReu normalCursorScript;
    [Tooltip("Heavy physics/gravity cursor script. Gets ENABLED for the duration of Mini Game 5, regardless of any click count.")]
    public FollowMousePhysics physicsCursorScript;
    [Tooltip("The Mini Game 1 struggle script that also watches physicsCursorScript. Must be DISABLED during Mini Game 5, otherwise it will think Mini Game 1 restarted and auto-turn-off gravity after 5 clicks.")]
    public StruggleTimerController struggleTimerController;
    [Tooltip("How long (seconds) Mini Game 5 stays active before it auto-ends.")]
    public float miniGame5Duration = 60f;
    [Tooltip("Break time (seconds) after Mini Game 5 ends, same style as the other breaks.")]
    public float breakTimeAfterMiniGame5 = 15f;

    [Header("Mini Game 6 - Shuffle (Fake Button Spawner)")]
    [Tooltip("Drag the 'FakeButtonMiniggame' GameObject here (holds FakeButtonSpawner + MiniGame6ShuffleController). Must start DISABLED in the scene.")]
    public GameObject shuffleMiniGameObject;
    [Tooltip("Break time (seconds) after Mini Game 6 ends, same style as the other breaks.")]
    public float breakTimeAfterShuffle = 15f;

    [Header("Q&A (after Mini Game 6)")]
    [Tooltip("Drag the Canvas GameObject that holds the QAManager script here. Must start DISABLED in the scene.")]
    public GameObject qaCanvasObject;
    [Tooltip("Break time (seconds) after the Q&A quiz finishes, same style as the other breaks.")]
    public float breakTimeAfterQA = 15f;

    [Header("Mini Game 7 - Push Button (PushAndCollide)")]
    [Tooltip("How long (seconds) Mini Game 7 stays active before it auto-ends.")]
    public float miniGame7Duration = 60f;
    [Tooltip("Break time (seconds) after Mini Game 7 ends, same style as the other breaks.")]
    public float breakTimeAfterSkillCheck = 15f;
    [Tooltip("Drag the 'skillcheck' GameObject(s) here (the ones holding the skill check UI/logic). Must start DISABLED in the scene; this script will SetActive(true) them when Mini Game 7 starts, and SetActive(false) them again when it ends.")]
    public GameObject[] skillCheckObjects;

    [Header("Mini Game 8 - Red Light Green Light")]
    [Tooltip("Drag the GameObject holding SimpleRedLightGreenLight here. Must start DISABLED in the scene.")]
    public GameObject redLightGreenLightObject;
    [Tooltip("How long (seconds) Mini Game 8 stays active before it auto-ends.")]
    public float miniGame8Duration = 60f;
    [Tooltip("Break time (seconds) after Mini Game 8 ends, same style as the other breaks.")]
    public float breakTimeAfterRedLight = 15f;

    [Header("Mini Game 9")]
    [Tooltip("Drag the Mini Game 9 GameObject here. Must start DISABLED in the scene; this script will SetActive(true) it after the break following Mini Game 8.")]
    public GameObject miniGame9Object;
    [Tooltip("How long (seconds) Mini Game 9 stays active before it auto-ends.")]
    public float miniGame9Duration = 60f;
    [Tooltip("Break time (seconds) after Mini Game 9 ends, same style as the other breaks.")]
    public float breakTimeAfterMiniGame9 = 15f;
    [Tooltip("Drag the GameObject holding Phase2Controller here. Right after the break following Mini Game 9 finishes, this script will call Phase2Controller.StartPhase2().")]
    public Phase2Controller phase2Controller;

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
                StartMiniGame4Flip();
            }));
        }
    }

    // ---------- MINI GAME 4 (FLIP / SANS THROW) ----------

    private void StartMiniGame4Flip()
    {
        if (flipMiniGameObject != null)
        {
            flipMiniGameObject.SetActive(true);
            Debug.Log("Mini Game 4 (Flip) Activated - จะทำงาน " + miniGame4Duration + " วินาที");
            StartCoroutine(RunMiniGame4Timer());
        }
        else
        {
            Debug.LogWarning("[MiniGameController] flipMiniGameObject ยังไม่ได้ลากใส่ใน Inspector!");
        }
    }

    private IEnumerator RunMiniGame4Timer()
    {
        yield return new WaitForSeconds(miniGame4Duration);

        MiniGame4Completed();
    }

    public void MiniGame4Completed()
    {
        Debug.Log("Mini Game 4 (Flip) Complete");

        if (flipMiniGameObject != null)
        {
            flipMiniGameObject.SetActive(false);
        }

        if (miniGameRunning) return;
        miniGameRunning = true;
        StartCoroutine(BreakRoutine(breakTimeAfterFlip, () => {
            Debug.Log("จบช่วงพักหลัง Mini Game 4 เรียบร้อย");
            miniGameRunning = false;
            StartMiniGame5();
        }));
    }

    // ---------- MINI GAME 5 (BUTTON MOVE + GRAVITY) ----------

    private void StartMiniGame5()
    {
        if (circleCountDown != null)
        {
            circleCountDown.buttonmovement = true;
        }
        else
        {
            Debug.LogWarning("[MiniGameController] circleCountDown ยังไม่ได้ลากใส่ใน Inspector!");
        }

        // ปิด StruggleTimerController ก่อน ไม่งั้นมันจะคิดว่า Mini Game 1 เริ่มใหม่
        // (มันคอยเช็ค physicsCursorScript.enabled เปลี่ยนจาก false->true) แล้วพอครบ 5 คลิก
        // มันจะสั่งปิด gravity เองทันที ทั้งที่ Mini Game 5 ต้องเปิดค้างไว้เต็ม 1 นาที
        if (struggleTimerController != null) struggleTimerController.enabled = false;
        else Debug.LogWarning("[MiniGameController] struggleTimerController ยังไม่ได้ลากใส่ใน Inspector! (gravity อาจหลุดก่อนเวลาถ้ากดครบ 5 คลิก)");

        if (normalCursorScript != null) normalCursorScript.enabled = false;
        else Debug.LogWarning("[MiniGameController] normalCursorScript ยังไม่ได้ลากใส่ใน Inspector!");

        if (physicsCursorScript != null) physicsCursorScript.enabled = true;
        else Debug.LogWarning("[MiniGameController] physicsCursorScript ยังไม่ได้ลากใส่ใน Inspector!");

        Debug.Log("Mini Game 5 (Button Move + Gravity) Activated - จะทำงาน " + miniGame5Duration + " วินาที (ไม่สนจำนวนคลิก)");
        StartCoroutine(RunMiniGame5Timer());
    }

    private IEnumerator RunMiniGame5Timer()
    {
        yield return new WaitForSeconds(miniGame5Duration);

        MiniGame5Completed();
    }

    public void MiniGame5Completed()
    {
        Debug.Log("Mini Game 5 (Button Move + Gravity) Complete");

        if (circleCountDown != null) circleCountDown.buttonmovement = false;
        if (physicsCursorScript != null) physicsCursorScript.enabled = false;
        if (normalCursorScript != null) normalCursorScript.enabled = true;

        // เปิด StruggleTimerController กลับคืนไว้เผื่อใช้งานในอนาคต
        // (ตอนนี้ physicsCursorScript ปิดอยู่แล้ว มันจะยังไม่เริ่มทำงานจนกว่าจะมีอะไรมาเปิด physics cursor อีกครั้ง)
        if (struggleTimerController != null) struggleTimerController.enabled = true;

        if (miniGameRunning) return;
        miniGameRunning = true;
        StartCoroutine(BreakRoutine(breakTimeAfterMiniGame5, () => {
            Debug.Log("จบช่วงพักหลัง Mini Game 5 เรียบร้อย");
            miniGameRunning = false;
            StartMiniGame6();
        }));
    }

    // ---------- MINI GAME 6 (SHUFFLE) ----------

    private void StartMiniGame6()
    {
        if (shuffleMiniGameObject != null)
        {
            shuffleMiniGameObject.SetActive(true);
            Debug.Log("Mini Game 6 (Shuffle) Activated - จะเร็วขึ้นเรื่อยๆ ตามจำนวนรอบ");
        }
        else
        {
            Debug.LogWarning("[MiniGameController] shuffleMiniGameObject ยังไม่ได้ลากใส่ใน Inspector!");
        }
    }

    // Called by MiniGame6ShuffleController.OnDisable() the moment
    // FakeButtonSpawner finishes all its rounds and deactivates itself.
    public void MiniGame6Completed()
    {
        Debug.Log("Mini Game 6 (Shuffle) Complete");

        if (miniGameRunning) return;
        miniGameRunning = true;
        StartCoroutine(BreakRoutine(breakTimeAfterShuffle, () => {
            Debug.Log("จบช่วงพักหลัง Mini Game 6 เรียบร้อย");
            miniGameRunning = false;
            StartQA();
        }));
    }

    // ---------- Q&A (AFTER MINI GAME 6) ----------

    private void StartQA()
    {
        if (qaCanvasObject != null)
        {
            qaCanvasObject.SetActive(true); // QAManager.OnEnable() ทำงานเองทันที (ขึ้นคำถามข้อแรก)
            Debug.Log("Q&A Activated");
            StartCoroutine(WaitUntilQAFinished());
        }
        else
        {
            Debug.LogWarning("[MiniGameController] qaCanvasObject ยังไม่ได้ลากใส่ใน Inspector!");
        }
    }

    private IEnumerator WaitUntilQAFinished()
    {
        // ต้องรอ 1 เฟรมก่อน กันเคสที่ SetActive(true) กับการเช็ค activeSelf
        // อยู่ในเฟรมเดียวกันจนอ่านค่าผิดจังหวะ
        yield return null;

        // QAManager ตอบคำถามครบแล้วจะสั่ง gameObject.SetActive(false) เองใน DisappearRoutine()
        // (ดู EndQuiz() -> DisappearRoutine() ใน QAManager.cs) - เราแค่รอจนกว่ามันจะปิดตัวเอง
        while (qaCanvasObject != null && qaCanvasObject.activeSelf)
        {
            yield return null;
        }

        QAFinished();
    }

    private void QAFinished()
    {
        Debug.Log("Q&A Complete");

        if (miniGameRunning) return;
        miniGameRunning = true;
        StartCoroutine(BreakRoutine(breakTimeAfterQA, () => {
            Debug.Log("จบช่วงพักหลัง Q&A เรียบร้อย");
            miniGameRunning = false;
            StartMiniGame7();
        }));
    }

    // ---------- MINI GAME 7 (PUSH BUTTON) ----------

    private void StartMiniGame7()
    {
        if (skillCheckObjects != null)
        {
            foreach (GameObject obj in skillCheckObjects)
            {
                if (obj != null) obj.SetActive(true);
            }
        }

        Debug.Log("Mini Game 7 (Push Button) Activated - จะทำงาน " + miniGame7Duration + " วินาที");
        StartCoroutine(RunMiniGame7Timer());
    }

    private IEnumerator RunMiniGame7Timer()
    {
        yield return new WaitForSeconds(miniGame7Duration);
        MiniGame7Completed();
    }

    private void MiniGame7Completed()
    {
        Debug.Log("Mini Game 7 (Push Button) Complete");

        if (skillCheckObjects != null)
        {
            foreach (GameObject obj in skillCheckObjects)
            {
                if (obj != null) obj.SetActive(false);
            }
        }

        if (miniGameRunning) return;
        miniGameRunning = true;
        StartCoroutine(BreakRoutine(breakTimeAfterSkillCheck, () => {
            Debug.Log("จบช่วงพักหลัง Mini Game 7 เรียบร้อย");
            miniGameRunning = false;
            StartMiniGame8();
        }));
    }

    // ---------- MINI GAME 8 (RED LIGHT GREEN LIGHT) ----------

    private void StartMiniGame8()
    {
        if (redLightGreenLightObject != null)
        {
            redLightGreenLightObject.SetActive(true); // SimpleRedLightGreenLight.OnEnable() เริ่มวน LightCycle เอง
            Debug.Log("Mini Game 8 (Red Light Green Light) Activated - จะทำงาน " + miniGame8Duration + " วินาที");
            StartCoroutine(RunMiniGame8Timer());
        }
        else
        {
            Debug.LogWarning("[MiniGameController] redLightGreenLightObject ยังไม่ได้ลากใส่ใน Inspector!");
        }
    }

    private IEnumerator RunMiniGame8Timer()
    {
        yield return new WaitForSeconds(miniGame8Duration);

        MiniGame8Completed();
    }

    private void MiniGame8Completed()
    {
        Debug.Log("Mini Game 8 (Red Light Green Light) Complete");

        if (redLightGreenLightObject != null)
        {
            redLightGreenLightObject.SetActive(false); // ทริกเกอร์ OnDisable() ของสคริปต์ตัวนั้น หยุด LightCycle ทันที
        }

        if (miniGameRunning) return;
        miniGameRunning = true;
        StartCoroutine(BreakRoutine(breakTimeAfterRedLight, () => {
            Debug.Log("จบช่วงพักหลัง Mini Game 8 เรียบร้อย");
            miniGameRunning = false;
            StartMiniGame9();
        }));
    }

    // ---------- MINI GAME 9 ----------

    private void StartMiniGame9()
    {
        if (miniGame9Object != null)
        {
            miniGame9Object.SetActive(true);
            Debug.Log("Mini Game 9 Activated - จะทำงาน " + miniGame9Duration + " วินาที");
            StartCoroutine(RunMiniGame9Timer());
        }
        else
        {
            Debug.LogWarning("[MiniGameController] miniGame9Object ยังไม่ได้ลากใส่ใน Inspector!");
        }
    }

    private IEnumerator RunMiniGame9Timer()
    {
        yield return new WaitForSeconds(miniGame9Duration);

        MiniGame9Completed();
    }

    private void MiniGame9Completed()
    {
        Debug.Log("Mini Game 9 Complete");

        if (miniGame9Object != null)
        {
            miniGame9Object.SetActive(false);
        }

        if (miniGameRunning) return;
        miniGameRunning = true;
        StartCoroutine(BreakRoutine(breakTimeAfterMiniGame9, () => {
            Debug.Log("จบช่วงพักหลัง Mini Game 9 เรียบร้อย");
            miniGameRunning = false;

            if (phase2Controller != null)
            {
                Debug.Log("[MiniGameController] เริ่ม Phase 2");
                phase2Controller.StartPhase2();
            }
            else
            {
                Debug.LogWarning("[MiniGameController] phase2Controller ยังไม่ได้ลากใส่ใน Inspector!");
            }
        }));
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