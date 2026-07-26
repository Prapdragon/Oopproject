using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndingManager : MonoBehaviour
{
    // สร้างตัวเลือก (Dropdown) สำหรับระบุประเภทฉากจบ
    public enum EndingType
    {
        GoodEnd,
        BadEnd
    }

    [Header("ตั้งค่าฉากจบ")]
    public EndingType currentEnding;       // เลือกประเภทฉากจบใน Inspector
    public string nextSceneName;           // ชื่อ Scene ถัดไปที่ต้องการโหลด

    [Header("ตั้งค่า Fade (เฉพาะ Good End)")]
    public Image blackFadeImage;           // ลาก UI Image สีดำมาใส่ตรงนี้
    public float fadeDuration = 1.5f;      // ระยะเวลาที่ใช้เฟดให้จอดำสนิท

    // ฟังก์ชันนี้จะทำงานอัตโนมัติทันทีที่ GameObject นี้ถูก SetActive(true)
    private void OnEnable()
    {
        CheckEnding();
    }

    // ระบบเช็คเงื่อนไข
    private void CheckEnding()
    {
        if (currentEnding == EndingType.BadEnd)
        {
            TriggerBadEnd();
        }
        else if (currentEnding == EndingType.GoodEnd)
        {
            TriggerGoodEnd();
        }
    }

    // Method สำหรับ Bad End
    private void TriggerBadEnd()
    {
        Debug.Log("เข้าสู่ Bad End -> ไม่มีการ Fade");
        // ข้ามไปโหลด Scene ถัดไปทันที
        SceneManager.LoadScene(nextSceneName);
    }

    // Method สำหรับ Good End
    private void TriggerGoodEnd()
    {
        Debug.Log("เข้าสู่ Good End -> เริ่ม Fade จอดำ");
        
        if (blackFadeImage != null)
        {
            // เริ่มต้นการทำ Coroutine เพื่อให้ภาพค่อยๆ ดำ
            StartCoroutine(FadeToBlackAndLoad());
        }
        else
        {
            Debug.LogError("ยังไม่ได้ใส่รูป Black Fade Image ใน Inspector! โหลดซีนทันทีแทน");
            SceneManager.LoadScene(nextSceneName);
        }
    }

    // ระบบทำให้จอมืดแบบค่อยเป็นค่อยไป
    private IEnumerator FadeToBlackAndLoad()
    {
        // เปิดใช้งาน Image สีดำก่อน
        blackFadeImage.gameObject.SetActive(true);
        
        // ตั้งค่าให้โปร่งใส 100% ในตอนแรก
        Color fadeColor = blackFadeImage.color;
        fadeColor.a = 0f;
        blackFadeImage.color = fadeColor;

        float timer = 0f;

        // ค่อยๆ เพิ่มค่า Alpha จนกว่าจะมืดสนิท
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            fadeColor.a = Mathf.Lerp(0f, 1f, timer / fadeDuration);
            blackFadeImage.color = fadeColor;
            
            // รอเฟรมถัดไป
            yield return null;
        }

        // เมื่อจอดำสนิทแล้ว โหลด Scene ถัดไป
        SceneManager.LoadScene(nextSceneName);
    }
}