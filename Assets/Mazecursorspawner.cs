using UnityEngine;
using UnityEngine.InputSystem;

public class MazeCursorSpawner : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Drag the ObjectSlider component that lives on the maze GameObject.")]
    public ObjectSlider mazeSlider;

    [Tooltip("Camera used to convert a spawn point's world position into screen coordinates. Leave empty to auto-use Camera.main.")]
    public Camera mainCamera;

    [Tooltip("Drag the In-Game Cursor GameObject here.")]
    public Transform cursorTransform;

    [Tooltip("Drag the SpriteRenderer of the Cursor (if you want to change its sprite on spawn).")]
    public SpriteRenderer cursorSpriteRenderer;

    [Header("Spawn Points")]
    [Tooltip("Drag exactly 4 empty GameObjects marking the possible cursor spawn locations inside the maze.")]
    public Transform[] spawnPoints = new Transform[4];

    [Header("Cursor Sprites Set")]
    [Tooltip("Drag your sprite variations here to change the cursor appearance on spawn.")]
    public Sprite[] cursorSprites;

    [Header("Arrival Detection")]
    public float arrivalThreshold = 0.05f;

    private bool hasTriggered = false;

    void Start()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        // Auto-find Cursor object if not set
        if (cursorTransform == null)
        {
            GameObject cursorObj = GameObject.Find("Cursor");
            if (cursorObj != null)
            {
                cursorTransform = cursorObj.transform;
                cursorSpriteRenderer = cursorObj.GetComponent<SpriteRenderer>();
            }
        }
    }

    void Update()
    {
        if (hasTriggered || mazeSlider == null) return;

        float distance = Vector3.Distance(mazeSlider.transform.position, mazeSlider.enableTargetPosition);

        if (distance <= arrivalThreshold)
        {
            hasTriggered = true;
            SpawnCursorAtRandomPoint();
        }
    }

    private void SpawnCursorAtRandomPoint()
    {
        if (spawnPoints == null || spawnPoints.Length == 0) return;

        int randomIndex = Random.Range(0, spawnPoints.Length);
        Transform chosen = spawnPoints[randomIndex];

        if (chosen == null) return;

        // 1. วาร์ปเคอร์เซอร์ระบบ (OS Hardware Mouse)
        if (Mouse.current != null && mainCamera != null)
        {
            Vector3 screenPos = mainCamera.WorldToScreenPoint(chosen.position);
            Mouse.current.WarpCursorPosition(new Vector2(screenPos.x, screenPos.y));
        }

        // 2. [แก้จุดนี้] วาร์ปตัว Model / Sprite ในเกมโดยตรงทันที (ไม่ให้ติด Collider ลากตาม)
        if (cursorTransform != null)
        {
            // รักษาระดับค่า Z เดิมไว้ แล้วเปลี่ยน X, Y ไปที่จุด Spawn ทันที
            cursorTransform.position = new Vector3(chosen.position.x, chosen.position.y, cursorTransform.position.z);

            // ถ้ามี Rigidbody2D ให้เคลียร์ความเร็วสะสม (Velocity) ออกด้วย ไม่ให้แรงเหวี่ยงตกค้าง
            Rigidbody2D rb = cursorTransform.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.angularVelocity = 0f;
            }
        }

        // 3. สุ่มเปลี่ยนภาพ Sprite (ถ้ามี)
        ChangeCursorSprite();

        Debug.Log($"[MazeCursorSpawner] BOTH OS Mouse and In-Game Model warped to '{chosen.name}'.");
    }

    private void ChangeCursorSprite()
    {
        if (cursorSpriteRenderer != null && cursorSprites != null && cursorSprites.Length > 0)
        {
            int randomSpriteIndex = Random.Range(0, cursorSprites.Length);
            cursorSpriteRenderer.sprite = cursorSprites[randomSpriteIndex];
        }
    }

    public void ResetTrigger()
    {
        hasTriggered = false;
    }
}