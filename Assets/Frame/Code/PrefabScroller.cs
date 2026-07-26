using System.Collections;
using UnityEngine;

public class PrefabScroller : MonoBehaviour
{
    [Header("เลือกใส่อย่างใดอย่างหนึ่ง (Prefab หรือ Sprite)")]
    public GameObject bgPrefab;
    public Sprite bgSprite;

    [Header("Phase 2 - พื้นหลังชุดที่ 2 (เลือกใส่อย่างใดอย่างหนึ่งเหมือนกัน)")]
    [Tooltip("ถ้าใส่ไว้ทั้งคู่ (Prefab กับ Sprite) จะใช้ Prefab ก่อนเหมือนพื้นหลังชุดแรก")]
    public GameObject bgPrefabPhase2;
    public Sprite bgSpritePhase2;
    [Tooltip("หน่วงกี่วินาทีหลังลบพื้นหลังเก่า ก่อนจะ spawn พื้นหลัง Phase 2 ชุดใหม่")]
    public float spawnDelayAfterSwitch = 1f;

    [Header("ความเร็ว (เลื่อนขวาบน ให้ตั้งเป็นค่าบวก)")]
    public float speedX = 2f;
    public float speedY = 2f;

    [Header("ปรับขนาดภาพให้ใหญ่ขึ้น")]
    public float scaleMultiplier = 3f;

    [Header("การจัดเลเยอร์ (เฉพาะกรณีใช้ Sprite)")]
    public string sortingLayerName = "Default";
    public int orderInLayer = -10; // ค่าน้อยๆ จะอยู่หลังสุด

    private float width;
    private float height;
    private Transform[] tiles;
    private Camera cam;
    private Vector3 pivotOffset;

    void Start()
    {
        cam = Camera.main;
        BuildBackground(bgPrefab, bgSprite);
    }

    void Update()
    {
        if (tiles == null || tiles.Length == 0 || tiles[0] == null) return;

        Vector3 movement = new Vector3(speedX, speedY, 0) * Time.deltaTime;
        float camX = cam.transform.position.x;
        float camY = cam.transform.position.y;

        foreach (Transform t in tiles)
        {
            t.position += movement;

            float centerX = t.position.x - pivotOffset.x;
            float centerY = t.position.y - pivotOffset.y;

            // วาร์ปกลับเมื่อหลุดกรอบ (ซ้าย-ขวา)
            if (centerX > camX + width * 1.5f) t.position -= new Vector3(width * 3, 0, 0);
            else if (centerX < camX - width * 1.5f) t.position += new Vector3(width * 3, 0, 0);

            // วาร์ปกลับเมื่อหลุดกรอบ (บน-ล่าง)
            if (centerY > camY + height * 1.5f) t.position -= new Vector3(0, height * 3, 0);
            else if (centerY < camY - height * 1.5f) t.position += new Vector3(0, height * 3, 0);
        }
    }

    /// <summary>
    /// เรียกจาก Phase2Controller ตอนเข้าเฟส 2: ลบพื้นหลังชุดปัจจุบันทิ้ง
    /// รอ spawnDelayAfterSwitch วินาที แล้วสร้างพื้นหลังชุด Phase 2 ขึ้นมาแทน
    /// (ใช้ bgPrefabPhase2 ถ้ามี ไม่งั้นใช้ bgSpritePhase2)
    /// </summary>
    public void SwitchToPhase2Background()
    {
        StartCoroutine(SwitchBackgroundRoutine());
    }

    private IEnumerator SwitchBackgroundRoutine()
    {
        // ลบ tile ชุดเก่าทั้งหมดทิ้งก่อน
        if (tiles != null)
        {
            foreach (Transform t in tiles)
            {
                if (t != null) Destroy(t.gameObject);
            }
        }
        tiles = null;

        yield return new WaitForSeconds(spawnDelayAfterSwitch);

        BuildBackground(bgPrefabPhase2, bgSpritePhase2);
    }

    /// <summary>
    /// สร้าง template ต้นแบบจาก prefab หรือ sprite ที่ส่งเข้ามา แล้วก๊อปปี้เป็นตาราง 3x3
    /// ใช้ทั้งตอน Start() (พื้นหลังชุดแรก) และตอน SwitchToPhase2Background() (พื้นหลังชุด 2)
    /// </summary>
    private void BuildBackground(GameObject prefab, Sprite sprite)
    {
        GameObject templateObject;

        // 1. สร้าง Template ต้นแบบสำหรับก๊อปปี้
        if (prefab != null)
        {
            // ถ้าใส่ Prefab มา ให้ใช้ Prefab เป็นต้นแบบ
            templateObject = Instantiate(prefab);
            templateObject.SetActive(false);
        }
        else if (sprite != null)
        {
            // ถ้าใส่ Sprite ธรรมดามา ให้โค้ดสร้าง GameObject ให้เองอัตโนมัติ
            templateObject = new GameObject("SpriteTemplate");
            SpriteRenderer srTemplate = templateObject.AddComponent<SpriteRenderer>();
            srTemplate.sprite = sprite;
            srTemplate.sortingLayerName = sortingLayerName;
            srTemplate.sortingOrder = orderInLayer;
            templateObject.SetActive(false);
        }
        else
        {
            Debug.LogError("[PrefabScroller] กรุณาใส่ Prefab หรือ Sprite อย่างใดอย่างหนึ่งใน Inspector!");
            return;
        }

        // 2. ตั้งค่าขนาดและหาจุดศูนย์กลาง
        templateObject.transform.localScale = new Vector3(scaleMultiplier, scaleMultiplier, 1);

        SpriteRenderer sr = templateObject.GetComponentInChildren<SpriteRenderer>();
        if (sr == null)
        {
            Debug.LogError("[PrefabScroller] ไม่พบ SpriteRenderer ใน Template");
            Destroy(templateObject);
            return;
        }

        width = sr.bounds.size.x;
        height = sr.bounds.size.y;

        // คำนวณระยะชดเชยของ Pivot
        pivotOffset = templateObject.transform.position - sr.bounds.center;

        // 3. สร้างตาราง 3x3 จาก Template
        tiles = new Transform[9];
        int i = 0;
        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                GameObject obj = Instantiate(templateObject, transform);
                obj.SetActive(true); // เปิดให้มองเห็น

                float posX = cam.transform.position.x + (x * width) + pivotOffset.x;
                float posY = cam.transform.position.y + (y * height) + pivotOffset.y;

                obj.transform.position = new Vector3(posX, posY, 0);
                tiles[i] = obj.transform;
                i++;
            }
        }

        // ลบ Template ต้นแบบทิ้งเมื่อก๊อปปี้ครบ 9 แผ่นแล้ว
        Destroy(templateObject);
    }
}