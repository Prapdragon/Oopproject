using UnityEngine;
using UnityEngine.InputSystem;

public class MazeWallCursorMovement : MonoBehaviour
{
    [Header("Wall Collision Settings")]
    [Tooltip("เลือก Layer ของกำแพง Maze")]
    public LayerMask wallLayer;
    public float cursorRadius = 0.15f;
    public bool isMazeActive = false; // เปิดใช้งานเฉพาะช่วง Mini Game 3

    private Camera mainCamera;

    private void Awake()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        // ทำงานเฉพาะตอนเล่น Maze เท่านั้น
        if (!isMazeActive || mainCamera == null) return;

        Vector3 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector3 targetPos = mainCamera.ScreenToWorldPoint(mouseScreenPos);
        targetPos.z = transform.position.z;

        Vector2 currentPos = transform.position;
        Vector2 direction = (Vector2)targetPos - currentPos;
        float distance = direction.magnitude;

        if (distance > 0.001f)
        {
            // ยิง CircleCast เช็คเฉพาะ Collider ที่ไม่ได้เปิด Is Trigger (กำแพง)
            RaycastHit2D hit = Physics2D.CircleCast(currentPos, cursorRadius, direction.normalized, distance, wallLayer);

            if (hit.collider != null && !hit.collider.isTrigger)
            {
                // หยุดชิดกำแพง ไม่ให้ข้าม
                float safeDistance = Mathf.Max(0, hit.distance - 0.001f);
                Vector2 safePos = currentPos + (direction.normalized * safeDistance);
                transform.position = new Vector3(safePos.x, safePos.y, transform.position.z);
            }
            else
            {
                transform.position = targetPos;
            }
        }
    }
}