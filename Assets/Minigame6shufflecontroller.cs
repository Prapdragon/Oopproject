using UnityEngine;
using System.Reflection;

// ATTACH TO: the SAME GameObject as FakeButtonSpawner (e.g. "FakeButtonMiniggame").
//
// This does NOT modify FakeButtonSpawner.cs or FakeCircleButton.cs in any way.
// It only:
//   1. Reads the public "swapDuration" field on FakeButtonSpawner and changes it
//      from the outside (that field is already public, so this is safe).
//   2. Reads the PRIVATE "currentRound" field via Reflection (read-only - never
//      writes to it) so it can know how far into the shuffle game we are, since
//      FakeButtonSpawner doesn't expose that publicly.
//   3. Uses OnDisable() to detect the moment FakeButtonSpawner finishes its
//      GameLoop() coroutine and calls "gameObject.SetActive(false)" on itself -
//      that's our signal that Mini Game 6 is complete, which we forward to
//      MiniGameController.
public class MiniGame6ShuffleController : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Drag the FakeButtonSpawner component (same GameObject) here. Auto-found if left empty.")]
    public FakeButtonSpawner spawner;

    [Tooltip("Drag the MiniGameController here so this can report back when the shuffle game ends.")]
    public MiniGameController miniGameController;

    [Header("Speed Ramp Settings")]
    [Tooltip("How much faster the LAST round is compared to the FIRST round. 2 = twice as fast (swapDuration halved).")]
    [Range(1f, 2f)]
    public float maxSpeedMultiplier = 2f;

    private float baseSwapDuration;
    private FieldInfo currentRoundField;
    private bool hasCachedBase = false;

    private void Awake()
    {
        if (spawner == null) spawner = GetComponent<FakeButtonSpawner>();

        // Grab the private "currentRound" field via reflection (read-only usage).
        currentRoundField = typeof(FakeButtonSpawner).GetField("currentRound", BindingFlags.NonPublic | BindingFlags.Instance);

        if (currentRoundField == null)
        {
            Debug.LogWarning("[MiniGame6ShuffleController] ไม่พบ field 'currentRound' ใน FakeButtonSpawner (อาจถูกเปลี่ยนชื่อ) - จะไม่สามารถเร่งความเร็วตามรอบได้");
        }
    }

    private void OnEnable()
    {
        // Cache the "base" (round-1) speed fresh every time the mini game starts,
        // in case someone tweaked swapDuration in the Inspector between plays.
        if (spawner != null)
        {
            baseSwapDuration = spawner.swapDuration;
            hasCachedBase = true;
        }
    }

    private void Update()
    {
        if (!hasCachedBase || spawner == null || currentRoundField == null) return;
        if (spawner.totalRoundsToPlay <= 1) return; // nothing to ramp if there's only 1 round

        int currentRound = (int)currentRoundField.GetValue(spawner);

        float progress = Mathf.Clamp01((float)currentRound / (float)(spawner.totalRoundsToPlay - 1));
        float speedMultiplier = Mathf.Lerp(1f, maxSpeedMultiplier, progress);

        spawner.swapDuration = baseSwapDuration / speedMultiplier;
    }

    private void OnDisable()
    {
        // FakeButtonSpawner sets its own gameObject inactive at the very end of
        // GameLoop() once all rounds are done - that's exactly when this fires.
        if (miniGameController != null)
        {
            miniGameController.MiniGame6Completed();
        }
    }
}