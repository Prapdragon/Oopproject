using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.InputSystem;

/// ============================================================================
///  Phase2Controller
/// ============================================================================
///  คุม flow ทั้งหมดของ "Phase รอบ 2" ตามลำดับ:
///
///   1. Mini1 รอบ2 (หนัก 2 เท่า)
///   2. Mini2+3   (cage สุ่มโผล่ระหว่างเล่น maze)
///   3. Mini6+7   (ชัฟเฟิล -> จบแล้วขึ้น skill check 20 วิ)
///   4. Mini4+5   (เฉพาะ buttonmove)
///   5. Mini8     (โผล่ถี่ขึ้น 2 เท่า)
///   6. Mini9     (ปุ่มนิ่งแค่ 2 วิ แล้ววาปตลอด)
///   7. Mini4+6   (ชัฟเฟิล + flip)
///   8. Mini3+8   (maze + red light green light)
///   9. Mini3+9   (maze + light out)
///  10. Mini3+7   (skill check 2 ที -> maze)
///  11. Mini4+5   (ซ้ำ)
///  12. Mini1+7   (ปิด struggle, กดโดนทั้ง 2 จุด, 1 นาที)
///
///  ⚠️ สมมติฐาน / จุดที่ต้องต่อเพิ่มเอง:
///   - Mini7 (SkillCheckManager) ไม่มีซอร์สโค้ดให้ในโปรเจกต์นี้ จึงคุมแค่
///     เปิด/ปิด GameObject เท่านั้น ส่วนการนับ "กดโดน" ให้ไปผูก UnityEvent
///     ของ SkillCheckManager (เช่น On Great Success / On Good Success) เข้ากับ
///     เมธอด OnMini7Hit() ของสคริปต์นี้ผ่าน Inspector
///   - "Flip" mechanic ของ Mini4+6 ไม่มีสคริปต์ต้นฉบับ ใส่เป็น placeholder
///     GameObject ไว้ก่อน (เปิด/ปิดเฉยๆ ไม่มีผลต่อเกม ตามที่ user ระบุว่า
///     "กดติด flip ก็ไม่มีอะไร")
///   - Mini9 แบบเดี่ยว (ปุ่มวาปทุก 2 วิ) เขียน logic เสริมให้ในไฟล์นี้เอง
///     โดยเข้าถึง field public (targetPosition/isSlidingExternally) ของ
///     CircleCountDown ตรงๆ (แบบเดียวกับที่ FakeButtonSpawner ทำอยู่แล้ว)
///   - ใช้ Reflection อ่าน private field บางตัว (เช่น isButtonActive,
///     struggleFinished) แบบ read-only เท่านั้น ไม่มีการแก้ไขซอร์สเดิม
///     (สไตล์เดียวกับ MiniGame6ShuffleController ที่มีอยู่แล้วในโปรเจกต์)
/// ============================================================================
public class Phase2Controller : MonoBehaviour
{
    // ------------------------------------------------------------------
    [Header("General")]
    public bool autoStartOnEnable = false;
    public MiniGameController miniGameController; // เผื่อเรียก event รวม Phase2 จบ

    [Header("Background")]
    [Tooltip("ลาก PrefabScroller ที่คุมพื้นหลังมาใส่ตรงนี้ - จะสั่งสลับเป็นพื้นหลัง Phase 2 อัตโนมัติตอนเริ่ม RunPhase2()")]
    public PrefabScroller backgroundScroller;

    // ------------------------------------------------------------------
    [Header("Mini1 - Struggle (หนัก x2)")]
    public StruggleTimerController mini1;
    [Tooltip("ตัวคูณความยาก: requiredClicks และ maxDownwardForceMultiplier จะถูกคูณด้วยค่านี้")]
    public float mini1DifficultyMultiplier = 2f;

    // ------------------------------------------------------------------
    [Header("Mini2 - Cage (Lockcursor) - โผล่สุ่มระหว่างเล่น Mini3")]
    [Tooltip("Prefab ที่มี component Lockcursor ติดอยู่")]
    public GameObject cagePrefab;
    [Tooltip("จุดสุ่มตำแหน่งที่ cage จะโผล่ (ถ้าไม่ใส่ จะใช้ตำแหน่ง cageSpawnParent ตรงๆ)")]
    public Transform[] cageSpawnPoints;
    public Transform cageSpawnParent;
    [Tooltip("ช่วงเวลาสุ่ม (min,max) วินาที ระหว่างที่ cage แต่ละอันจะโผล่มา")]
    public Vector2 cageSpawnIntervalRange = new Vector2(6f, 12f);

    // ------------------------------------------------------------------
    [Header("Mini3 - Maze")]
    public ObjectSlider mazeSlider;
    public MazeCursorSpawner mazeCursorSpawner;
    public MazeExitButton mazeExitButton;
    public MazeWallCursorMovement mazeWallMovement;

    // ------------------------------------------------------------------
    [Header("Mini4 - Shuffle พื้นฐาน (ไม่มี speed ramp)")]
    public FakeButtonSpawner mini4Shuffle;

    // ------------------------------------------------------------------
    [Header("Mini5 - ปุ่ม CircleCountDown (โหมด buttonmovement)")]
    public CircleCountDown mini5Button;

    // ------------------------------------------------------------------
    [Header("Mini6 - Shuffle + Speed Ramp")]
    public FakeButtonSpawner mini6Shuffle;
    public MiniGame6ShuffleController mini6Ramp;

    // ------------------------------------------------------------------
    [Header("Mini7 - Skill Check (สคริปต์ภายนอก ไม่มีซอร์สในโปรเจกต์นี้)")]
    [Tooltip("GameObject หลักของ SkillCheckManager - แค่เปิด/ปิดจากตรงนี้")]
    public GameObject mini7SkillCheckObject;
    private int mini7HitCount = 0;
    private bool mini7Counting = false;

    // ------------------------------------------------------------------
    [Header("Mini8 - Red Light Green Light")]
    public SimpleRedLightGreenLight mini8;
    [Tooltip("ระยะเวลาที่ให้ Mini8 เล่นแบบเดี่ยว (สเต็ปที่ 5)")]
    public float mini8StandaloneDuration = 30f;

    // ------------------------------------------------------------------
    [Header("Mini9 - ห้องมืด + ปุ่มวาปอัตโนมัติ")]
    public LightOut mini9LightOut;
    [Tooltip("ปุ่มที่จะให้วาปตำแหน่งทุกๆ mini9WarpInterval วินาที")]
    public CircleCountDown mini9Button;
    [Tooltip("จุดวาร์ปที่เป็นไปได้ ถ้าไม่ใส่จะสุ่มรอบตำแหน่งเริ่มต้นแทน")]
    public Transform[] mini9WarpSlots;
    public float mini9WarpInterval = 2f;
    [Tooltip("ระยะเวลาที่ให้ Mini9 เล่นแบบเดี่ยว (สเต็ปที่ 6)")]
    public float mini9StandaloneDuration = 30f;
    [Tooltip("รัศมีสุ่มรอบตำแหน่งเดิม ถ้าไม่ได้ใส่ mini9WarpSlots")]
    public float mini9RandomRadius = 3f;

    // ------------------------------------------------------------------
    [Header("Mini4+6 - Flip mechanic (placeholder, ยังไม่มีซอร์ส)")]
    public GameObject flipPlaceholderObject;

    // ------------------------------------------------------------------
    [Header("Mini1+7 (final combo)")]
    [Tooltip("60 วิ ตามที่ระบุ - ปิด struggle escalation ปกติ, เปิดสองจุดให้กดพร้อมกัน")]
    public float mini1And7Duration = 60f;
    [Tooltip("Reference ไปยัง target zone อีกจุดของ Mini1 ถ้าต้องแยกจาก mini5Button/mini1's own trigger")]
    public GameObject mini1SecondaryTargetZone;

    // ------------------------------------------------------------------
    private readonly List<GameObject> activeCages = new List<GameObject>();
    private GameObject currentCage; // กรงที่ spawn อยู่ตอนนี้ (มีได้ทีละตัวเท่านั้น)

    private void OnEnable()
    {
        if (autoStartOnEnable) StartCoroutine(RunPhase2());
    }

    public void StartPhase2()
    {
        StartCoroutine(RunPhase2());
    }

    // ========================================================================
    //  MAIN SEQUENCE
    // ========================================================================
    private IEnumerator RunPhase2()
    {
        Debug.Log("[Phase2] START");

        // ปิด background ชุดที่ 1 แล้วสลับเป็นชุด Phase 2 ทันทีที่เข้าเฟส
        // (ภายใน PrefabScroller จะรอ 1 วิ ตาม spawnDelayAfterSwitch แล้ว spawn sprite เองอัตโนมัติ)
        if (backgroundScroller != null)
        {
            backgroundScroller.SwitchToPhase2Background();
        }

        yield return Step01_Mini1Hard();
        yield return Step02_Mini2And3();
        yield return Step03_Mini6And7();
        yield return Step04_Mini4And5();
        yield return Step05_Mini8Alone();
        yield return Step06_Mini9Alone();
        yield return Step07_Mini4And6();
        yield return Step08_Mini3And8();
        yield return Step09_Mini3And9();
        yield return Step10_Mini3And7();
        yield return Step04_Mini4And5(); // ซ้ำตามลำดับที่กำหนด
        yield return Step11_Mini1And7Final();

        Debug.Log("[Phase2] COMPLETE");
    }

    // ========================================================================
    //  STEP 1 - Mini1 หนัก x2
    // ========================================================================
    private IEnumerator Step01_Mini1Hard()
    {
        Debug.Log("[Phase2] Step 1: Mini1 (x2 hard)");
        if (mini1 == null) yield break;

        float origMultiplier = mini1.maxDownwardForceMultiplier;
        int origClicks = mini1.requiredClicks;

        mini1.maxDownwardForceMultiplier = origMultiplier * mini1DifficultyMultiplier;
        mini1.requiredClicks = Mathf.CeilToInt(origClicks * mini1DifficultyMultiplier);

        // Force-trigger StartStruggle() by toggling physicsCursorScript enabled
        // (StruggleTimerController.Update() detects the false->true transition itself)
        if (mini1.physicsCursorScript != null)
        {
            mini1.physicsCursorScript.enabled = false;
            if (mini1.normalCursorScript != null) mini1.normalCursorScript.enabled = false;
            mini1.physicsCursorScript.enabled = true;
        }

        // รอจนกว่า struggleFinished (private field) จะเป็น true
        yield return WaitForPrivateBoolTrue(mini1, "struggleFinished");

        // คืนค่าความยากเดิม เผื่อรอบถัดไปใช้ mini1 ซ้ำ
        mini1.maxDownwardForceMultiplier = origMultiplier;
        mini1.requiredClicks = origClicks;
    }

    // ========================================================================
    //  STEP 2 - Mini2+3 : Maze พร้อม cage สุ่มโผล่เป็นระยะ
    // ========================================================================
    private IEnumerator Step02_Mini2And3()
    {
        Debug.Log("[Phase2] Step 2: Mini2+3 (cage + maze)");

        Coroutine cageRoutine = StartCoroutine(CageSpawnLoop());

        yield return RunMazeUntilComplete();

        StopCoroutine(cageRoutine);
        ClearAllCages();
    }

    /// <summary>
    /// สุ่ม spawn cage ทีละตัวเท่านั้น ห้าม spawn ทับกัน - หลังจากผู้เล่นหลุดกรง
    /// (Lockcursor destroy ตัวเองไปแล้ว) ค่อยเริ่มนับเวลาสุ่มรอบใหม่แล้ว spawn ตัวถัดไป
    /// </summary>
    private IEnumerator CageSpawnLoop()
    {
        while (true)
        {
            // ถ้ายังมีกรงค้างอยู่ (ยังไม่หลุด) ห้าม spawn ตัวใหม่ทับ - รอจนตัวเดิมถูกทำลายก่อน
            while (currentCage != null)
            {
                yield return null;
            }

            float wait = Random.Range(cageSpawnIntervalRange.x, cageSpawnIntervalRange.y);
            yield return new WaitForSeconds(wait);

            // เช็คซ้ำอีกครั้งเผื่อระหว่างรอมีบางอย่าง spawn คาไว้ (กันเหตุการณ์ชนกัน)
            if (currentCage == null)
            {
                SpawnCage();
            }
        }
    }

    private void SpawnCage()
    {
        if (cagePrefab == null) return;

        Vector3 spawnPos;
        if (cageSpawnPoints != null && cageSpawnPoints.Length > 0)
        {
            spawnPos = cageSpawnPoints[Random.Range(0, cageSpawnPoints.Length)].position;
        }
        else if (cageSpawnParent != null)
        {
            spawnPos = cageSpawnParent.position;
        }
        else
        {
            spawnPos = transform.position;
        }

        currentCage = Instantiate(cagePrefab, spawnPos, Quaternion.identity);
        activeCages.Add(currentCage);
        // Lockcursor.cs เรียก Destroy(gameObject) เองตอน BreakFree() อยู่แล้ว
        // จึงไม่ต้อง manual cleanup ตอนผู้เล่นหลุดกรงสำเร็จ - CageSpawnLoop() จะเห็นว่า
        // currentCage == null (เพราะ Unity destroy object แล้ว reference เทียบเท่า null)
        // แล้วค่อยเริ่มสุ่มรอบถัดไปเอง
    }

    private void ClearAllCages()
    {
        foreach (var cage in activeCages)
        {
            if (cage != null) Destroy(cage);
        }
        activeCages.Clear();
        currentCage = null;
    }

    /// <summary>
    /// เปิด maze (slider/cursor spawner/wall movement/exit button) แล้ว
    /// รอจนผู้เล่นออกจาก maze สำเร็จ (MazeExitButton ครบ requiredClicks)
    /// </summary>
    private IEnumerator RunMazeUntilComplete()
    {
        if (mazeSlider != null) mazeSlider.gameObject.SetActive(true);
        if (mazeCursorSpawner != null) mazeCursorSpawner.enabled = true;
        if (mazeWallMovement != null) mazeWallMovement.isMazeActive = true;

        if (mazeExitButton != null)
        {
            mazeExitButton.ActivateButton();
            // isButtonActive: true ตอน Activate, false ตอน CompleteMaze() เรียก DeactivateButton()
            yield return WaitForPrivateBoolFalse(mazeExitButton, "isButtonActive", waitForTrueFirst: true);
        }

        if (mazeWallMovement != null) mazeWallMovement.isMazeActive = false;
        if (mazeCursorSpawner != null) mazeCursorSpawner.enabled = false;
        // mazeSlider จะเลื่อนกลับตำแหน่งเดิมเองผ่าน MazeExitButton.CompleteMaze() -> SlideTo()
    }

    // ========================================================================
    //  STEP 3 - Mini6+7 : ชัฟเฟิลก่อน จบแล้วขึ้น skill check 20 วิ
    // ========================================================================
    private IEnumerator Step03_Mini6And7()
    {
        Debug.Log("[Phase2] Step 3: Mini6 (shuffle+ramp) then Mini7 (20s)");

        if (mini6Shuffle != null)
        {
            mini6Shuffle.gameObject.SetActive(true); // OnEnable -> StartShuffleGame()
            // FakeButtonSpawner ปิด gameObject ตัวเองตอนจบ GameLoop() พอดี
            yield return new WaitUntil(() => !mini6Shuffle.gameObject.activeSelf);
        }

        if (mini7SkillCheckObject != null)
        {
            mini7SkillCheckObject.SetActive(true);
            yield return new WaitForSeconds(20f);
            mini7SkillCheckObject.SetActive(false);
        }
    }

    // ========================================================================
    //  STEP 4 - Mini4+5 : Shuffle พื้นฐาน + ปุ่ม buttonmovement (เรียกซ้ำได้)
    // ========================================================================
    private IEnumerator Step04_Mini4And5()
    {
        Debug.Log("[Phase2] Step 4: Mini4+5 (shuffle + buttonmove)");

        bool origButtonMove = false;
        if (mini5Button != null)
        {
            origButtonMove = mini5Button.buttonmovement;
            mini5Button.buttonmovement = true; // บังคับเปิดโหมด buttonmove ระหว่าง combo นี้
        }

        if (mini4Shuffle != null)
        {
            mini4Shuffle.gameObject.SetActive(true);
            yield return new WaitUntil(() => !mini4Shuffle.gameObject.activeSelf);
        }

        if (mini5Button != null)
        {
            mini5Button.buttonmovement = origButtonMove; // คืนค่าเดิม
        }
    }

    // ========================================================================
    //  STEP 5 - Mini8 เดี่ยว โผล่ถี่ขึ้น 2 เท่า
    // ========================================================================
    private IEnumerator Step05_Mini8Alone()
    {
        Debug.Log("[Phase2] Step 5: Mini8 alone (2x frequency)");
        if (mini8 == null) yield break;

        float origGreen = mini8.greenLightTime;
        float origRed = mini8.redLightTime;

        mini8.greenLightTime = origGreen / 2f;
        mini8.redLightTime = origRed / 2f;

        mini8.gameObject.SetActive(true);
        yield return new WaitForSeconds(mini8StandaloneDuration);
        mini8.gameObject.SetActive(false);

        mini8.greenLightTime = origGreen;
        mini8.redLightTime = origRed;
    }

    // ========================================================================
    //  STEP 6 - Mini9 เดี่ยว: ปุ่มนิ่งแค่ 2 วิ แล้ววาปตลอด
    // ========================================================================
    private IEnumerator Step06_Mini9Alone()
    {
        Debug.Log("[Phase2] Step 6: Mini9 alone (auto-warp button)");
        if (mini9Button == null) yield break;

        Coroutine warpRoutine = StartCoroutine(Mini9AutoWarpLoop());
        yield return new WaitForSeconds(mini9StandaloneDuration);
        StopCoroutine(warpRoutine);

        // คืนปุ่มกลับตำแหน่งเดิมหลังจบ (เผื่อ combo อื่นใช้ mini9Button ต่อ)
        mini9Button.isSlidingExternally = false;
        mini9Button.targetPosition = mini9Button.originalButtonPosition;
    }

    private IEnumerator Mini9AutoWarpLoop()
    {
        Vector3 basePos = mini9Button.originalButtonPosition;

        while (true)
        {
            yield return new WaitForSeconds(mini9WarpInterval);

            Vector3 newPos;
            if (mini9WarpSlots != null && mini9WarpSlots.Length > 0)
            {
                newPos = mini9WarpSlots[Random.Range(0, mini9WarpSlots.Length)].position;
            }
            else
            {
                Vector2 offset = Random.insideUnitCircle * mini9RandomRadius;
                newPos = basePos + new Vector3(offset.x, offset.y, 0f);
            }

            // ใช้กลไกเดียวกับ FakeButtonSpawner: sliding externally + targetPosition
            mini9Button.isSlidingExternally = false; // ให้ Update() ของ CircleCountDown lerp ไปเอง
            mini9Button.targetPosition = newPos;
        }
    }

    // ========================================================================
    //  STEP 7 - Mini4+6 : ชัฟเฟิล + flip (placeholder, ไม่มีผลเมื่อกดโดน)
    // ========================================================================
    private IEnumerator Step07_Mini4And6()
    {
        Debug.Log("[Phase2] Step 7: Mini4+6 (shuffle + flip placeholder)");

        if (flipPlaceholderObject != null) flipPlaceholderObject.SetActive(true);

        if (mini6Shuffle != null)
        {
            mini6Shuffle.gameObject.SetActive(true);
            yield return new WaitUntil(() => !mini6Shuffle.gameObject.activeSelf);
        }

        if (flipPlaceholderObject != null) flipPlaceholderObject.SetActive(false);
    }

    // ========================================================================
    //  STEP 8 - Mini3+8 : Maze ก่อน แล้ว Red Light Green Light สุ่มขึ้นปกติ
    //           กดปุ่ม (CircleCountDown) ครบ 5 ครั้ง -> หายหมดทั้งคู่
    // ========================================================================
    private IEnumerator Step08_Mini3And8()
    {
        Debug.Log("[Phase2] Step 8: Mini3+8 (maze + red light green light)");

        if (mazeSlider != null) mazeSlider.gameObject.SetActive(true);
        if (mazeCursorSpawner != null) mazeCursorSpawner.enabled = true;
        if (mazeWallMovement != null) mazeWallMovement.isMazeActive = true;

        if (mini8 != null)
        {
            mini8.gameObject.SetActive(true);
            // ผูก event ลดเวลาปกติ (ถ้าไม่หยุดระหว่าง red light) เข้ากับ CircleCountDown.MinusTime()
            if (mini5Button != null)
            {
                mini8.onMovementDetectedEvent.AddListener(mini5Button.MinusTime);
            }
        }

        yield return WaitForClicksOnButton(mini5Button, requiredClicks: 5);

        if (mini8 != null)
        {
            if (mini5Button != null) mini8.onMovementDetectedEvent.RemoveListener(mini5Button.MinusTime);
            mini8.gameObject.SetActive(false);
        }

        if (mazeWallMovement != null) mazeWallMovement.isMazeActive = false;
        if (mazeCursorSpawner != null) mazeCursorSpawner.enabled = false;
        if (mazeSlider != null) mazeSlider.gameObject.SetActive(false);
    }

    /// <summary>
    /// นับคลิกซ้ายของเมาส์เฉพาะตอนที่ isPlayerInRange ของปุ่มเป็น true
    /// จนครบ requiredClicks แล้วจึงจบ (ใช้กับ combo Mini3+8)
    /// </summary>
    private IEnumerator WaitForClicksOnButton(CircleCountDown button, int requiredClicks)
    {
        int count = 0;
        while (count < requiredClicks)
        {
            if (button != null && button.isPlayerInRange
                && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                count++;
                Debug.Log($"[Phase2] Mini3+8 click {count}/{requiredClicks}");
            }
            yield return null;
        }
    }

    // ========================================================================
    //  STEP 9 - Mini3+9 : Maze ก่อน แล้วเปิด Light Out (มืดทั้งเขาวงกต)
    // ========================================================================
    private IEnumerator Step09_Mini3And9()
    {
        Debug.Log("[Phase2] Step 9: Mini3+9 (maze + light out)");

        if (mini9LightOut != null) mini9LightOut.gameObject.SetActive(true); // OnEnable -> fade to dark

        yield return RunMazeUntilComplete();

        if (mini9LightOut != null) mini9LightOut.TurnOffSmoothly();
    }

    // ========================================================================
    //  STEP 10 - Mini3+7 : Skill check ก่อน กดได้ 2 ที -> ปิด skill check
    //            -> ขึ้น maze -> กดปุ่มครบ 5 -> maze หาย
    // ========================================================================
    private IEnumerator Step10_Mini3And7()
    {
        Debug.Log("[Phase2] Step 10: Mini3+7 (skill check x2 then maze)");

        mini7HitCount = 0;
        mini7Counting = true;

        if (mini7SkillCheckObject != null) mini7SkillCheckObject.SetActive(true);

        // รอจนกว่า OnMini7Hit() (ผูกจาก UnityEvent ของ SkillCheckManager ใน Inspector)
        // จะถูกเรียกครบ 2 ครั้ง
        yield return new WaitUntil(() => mini7HitCount >= 2);

        mini7Counting = false;
        if (mini7SkillCheckObject != null) mini7SkillCheckObject.SetActive(false);

        yield return RunMazeUntilComplete();
    }

    /// <summary>
    /// ผูกเมธอดนี้เข้ากับ UnityEvent ของ SkillCheckManager
    /// (เช่น On Great Success / On Good Success) ผ่าน Inspector
    /// </summary>
    public void OnMini7Hit()
    {
        if (!mini7Counting) return;
        mini7HitCount++;
        Debug.Log($"[Phase2] Mini7 hit {mini7HitCount}");
    }

    // ========================================================================
    //  STEP 11 (final) - Mini1+7 : ปิด struggle escalation, ต้องกดโดนทั้ง 2 จุด,
    //            รันพร้อมกัน 1 นาที
    // ========================================================================
    private IEnumerator Step11_Mini1And7Final()
    {
        Debug.Log("[Phase2] Step 11 (final): Mini1+7 combo, 60s");

        // ปิด struggle escalation ปกติของ Mini1 แต่ยังใช้ physics cursor
        bool struggleComponentWasEnabled = false;
        if (mini1 != null)
        {
            struggleComponentWasEnabled = mini1.enabled;
            mini1.enabled = false; // ปิด logic การเพิ่ม downwardForce/นับคลิกของ StruggleTimerController

            if (mini1.physicsCursorScript != null)
            {
                if (mini1.normalCursorScript != null) mini1.normalCursorScript.enabled = false;
                mini1.physicsCursorScript.enabled = true;
            }
        }

        if (mini7SkillCheckObject != null) mini7SkillCheckObject.SetActive(true);
        if (mini1SecondaryTargetZone != null) mini1SecondaryTargetZone.SetActive(true);

        yield return new WaitForSeconds(mini1And7Duration);

        if (mini7SkillCheckObject != null) mini7SkillCheckObject.SetActive(false);
        if (mini1SecondaryTargetZone != null) mini1SecondaryTargetZone.SetActive(false);

        if (mini1 != null)
        {
            mini1.enabled = struggleComponentWasEnabled;
            if (mini1.normalCursorScript != null) mini1.normalCursorScript.enabled = true;
            if (mini1.physicsCursorScript != null) mini1.physicsCursorScript.enabled = false;
        }
    }

    // ========================================================================
    //  REFLECTION HELPERS (read-only access to private fields on other scripts,
    //  ไม่มีการแก้ไขซอร์สโค้ดเดิมเลย - สไตล์เดียวกับ MiniGame6ShuffleController)
    // ========================================================================
    private static object GetPrivateField(object obj, string fieldName)
    {
        if (obj == null) return null;
        FieldInfo field = obj.GetType().GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance);
        return field != null ? field.GetValue(obj) : null;
    }

    private IEnumerator WaitForPrivateBoolTrue(object obj, string fieldName)
    {
        while (true)
        {
            object val = GetPrivateField(obj, fieldName);
            if (val is bool b && b) yield break;
            yield return null;
        }
    }

    /// <param name="waitForTrueFirst">
    /// ถ้า true จะรอให้ field เป็น true ก่อน 1 ครั้ง แล้วค่อยรอให้กลับเป็น false
    /// (ใช้กับ MazeExitButton.isButtonActive ที่เริ่ม false -> true(Activate) -> false(Complete))
    /// </param>
    private IEnumerator WaitForPrivateBoolFalse(object obj, string fieldName, bool waitForTrueFirst = false)
    {
        if (waitForTrueFirst)
        {
            while (true)
            {
                object val = GetPrivateField(obj, fieldName);
                if (val is bool b && b) break;
                yield return null;
            }
        }

        while (true)
        {
            object val = GetPrivateField(obj, fieldName);
            if (val is bool b && !b) yield break;
            yield return null;
        }
    }
}