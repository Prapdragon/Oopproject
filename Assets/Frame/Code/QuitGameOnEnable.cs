using UnityEngine;

public class QuitGameOnEnable : MonoBehaviour
{
    private void OnEnable()
    {
        Debug.Log("กำลังปิดเกม...");

        // คำสั่งปิดเกม (จะทำงานเมื่อ Build เป็นไฟล์เกมจริง (.exe, .apk ฯลฯ) แล้วเท่านั้น)
        Application.Quit();

        // คำสั่งพิเศษเพื่อให้หยุด Play Mode ตอนทดสอบใน Unity Editor ได้ด้วย
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}