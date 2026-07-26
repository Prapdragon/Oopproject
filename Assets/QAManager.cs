using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events; 
using TMPro;

[System.Serializable]
public class QuestionData
{
    [TextArea(2, 5)]
    public string questionText;

    [Tooltip("รูปภาพประกอบคำถาม (ไม่บังคับใส่ - ถ้าไม่ใส่จะซ่อนช่องรูปไปเอง)")]
    public Sprite questionImage;

    public string[] answers;
    public int correctAnswerIndex; 
    
    [Header("Event Triggers")]
    [Tooltip("If checked, getting this question WRONG will trigger the On Wrong Answer event.")]
    public bool triggerWrongEvent = true;
    
    [Tooltip("If checked, getting this question CORRECT will trigger the On Correct Answer event.")]
    public bool triggerCorrectEvent = true;
}

[System.Serializable]
public class AnswerUI
{
    public Button button;
    public TMP_Text textComponent;
}

[RequireComponent(typeof(CanvasGroup))]
[RequireComponent(typeof(AudioSource))]
public class QAManager : MonoBehaviour
{
    [Header("UI Elements")]
    public TMP_Text questionUIText;   
    public AnswerUI[] answerButtons;    

    [Header("Question Image")]
    [Tooltip("ลาก UI Image ที่จะใช้โชว์รูปคำถามมาใส่ตรงนี้ (ไม่บังคับ - ถ้าไม่ใส่ระบบรูปจะถูกข้ามไปเฉยๆ)")]
    public Image questionImageDisplay;
    [Tooltip("ถ้าคำถามข้อไหนไม่มีรูป จะซ่อน GameObject ของ questionImageDisplay ไปเลยหรือไม่ (ถ้าไม่ติ๊ก จะโชว์ค้างไว้แต่ sprite เป็น null)")]
    public bool hideImageWhenNoneAssigned = true;

    [Header("Questions")]
    public List<QuestionData> questions;

    [Header("Juice & Polish Settings")]
    public float animationSpeed = 5f; 
    
    [Header("Sound Effects (SFX)")]
    public AudioClip appearSFX;
    public AudioClip correctSFX;
    public AudioClip incorrectSFX;
    public AudioClip finishSFX;
    public AudioClip disappearSFX;

    [Header("Custom Events")]
    public UnityEvent onWrongAnswer; 
    public UnityEvent onCorrectAnswer; 

    private int currentQuestionIndex = 0;
    private int score = 0;
    
    private CanvasGroup canvasGroup;
    private AudioSource audioSource;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    private void OnEnable()
    {
        currentQuestionIndex = 0;
        score = 0;
        
        StartCoroutine(AppearRoutine());
        
        if (questions.Count > 0)
            DisplayQuestion();
        else
            Debug.LogWarning("No questions added to the QAManager!");
    }

    private void DisplayQuestion()
    {
        if (currentQuestionIndex < questions.Count)
        {
            QuestionData currentQ = questions[currentQuestionIndex];
            questionUIText.text = currentQ.questionText;

            if (questionImageDisplay != null)
            {
                questionImageDisplay.sprite = currentQ.questionImage;

                if (hideImageWhenNoneAssigned)
                {
                    questionImageDisplay.gameObject.SetActive(currentQ.questionImage != null);
                }
            }

            for (int i = 0; i < answerButtons.Length; i++)
            {
                if (i < currentQ.answers.Length)
                {
                    answerButtons[i].button.gameObject.SetActive(true);
                    
                    if (answerButtons[i].textComponent != null)
                    {
                        answerButtons[i].textComponent.text = currentQ.answers[i];
                    }

                    int answerIndex = i; 
                    answerButtons[i].button.onClick.RemoveAllListeners();
                    answerButtons[i].button.onClick.AddListener(() => OnAnswerSelected(answerIndex));
                }
                else
                {
                    answerButtons[i].button.gameObject.SetActive(false);
                }
            }
        }
        else
        {
            EndQuiz();
        }
    }

    private void OnAnswerSelected(int selectedIndex)
    {
        QuestionData currentQ = questions[currentQuestionIndex];

        foreach (var btnUI in answerButtons)
        {
            btnUI.button.interactable = false;
        }

        if (selectedIndex == currentQ.correctAnswerIndex)
        {
            Debug.Log("Correct!");
            score++;
            if (correctSFX) audioSource.PlayOneShot(correctSFX);
            
            // Check if THIS specific question allows the correct event to trigger
            if (currentQ.triggerCorrectEvent)
            {
                onCorrectAnswer?.Invoke(); 
            }
        }
        else
        {
            Debug.Log("Incorrect!");
            if (incorrectSFX) audioSource.PlayOneShot(incorrectSFX);
            
            // Check if THIS specific question allows the wrong event to trigger
            if (currentQ.triggerWrongEvent)
            {
                onWrongAnswer?.Invoke(); 
            }
        }

        foreach (var btnUI in answerButtons)
        {
            btnUI.button.interactable = true;
        }

        currentQuestionIndex++;
        DisplayQuestion();
    }

    private void EndQuiz()
    {
        questionUIText.text = $"Quiz Finished!\nYour Score: {score} / {questions.Count}";
        
        if (finishSFX) audioSource.PlayOneShot(finishSFX);

        for (int i = 0; i < answerButtons.Length; i++)
        {
            answerButtons[i].button.gameObject.SetActive(false);
        }

        StartCoroutine(DisappearRoutine(2.5f));
    }

    private IEnumerator AppearRoutine()
    {
        if (appearSFX) audioSource.PlayOneShot(appearSFX);

        canvasGroup.alpha = 0f;
        transform.localScale = Vector3.one * 0.8f;

        float progress = 0f;
        while (progress < 1f)
        {
            progress += Time.deltaTime * animationSpeed;
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, progress);
            transform.localScale = Vector3.Lerp(Vector3.one * 0.8f, Vector3.one, progress);
            yield return null;
        }
        
        canvasGroup.alpha = 1f;
        transform.localScale = Vector3.one;
    }

    private IEnumerator DisappearRoutine(float delayBeforeClosing)
    {
        yield return new WaitForSeconds(delayBeforeClosing);

        if (disappearSFX) audioSource.PlayOneShot(disappearSFX);

        float progress = 0f;
        while (progress < 1f)
        {
            progress += Time.deltaTime * animationSpeed;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, progress);
            transform.localScale = Vector3.Lerp(Vector3.one, Vector3.one * 1.1f, progress);
            yield return null;
        }

        gameObject.SetActive(false);
    }
}