using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using TMPro; // NEW: Required to access TextMeshPro components

public class LightOut : MonoBehaviour
{
    [Header("Light Settings")]
    public GameObject cursorLight;
    public Light2D globalLight2D;

    [Header("UI Fading")]
    [Tooltip("Drag any TextMeshPro text here that should go dark with the room.")]
    public TMP_Text[] textsToFade;

    [Header("Transition Settings")]
    [Tooltip("How many seconds the fade transition takes.")]
    public float fadeDuration = 1.0f;

    private float originalGlobalLightIntensity;
    private Color[] originalTextColors; // Remembers the exact color/transparency of your text
    private Coroutine currentFadeCoroutine;
    private bool isTurningOff = false;

    private void Awake()
    {
        // Remember original brightness at start
        if (globalLight2D != null)
        {
            originalGlobalLightIntensity = globalLight2D.intensity;
        }

        // Save the original colors of all assigned text elements
        originalTextColors = new Color[textsToFade.Length];
        for (int i = 0; i < textsToFade.Length; i++)
        {
            if (textsToFade[i] != null)
            {
                originalTextColors[i] = textsToFade[i].color;
            }
        }
    }

    private void OnEnable()
    {
        isTurningOff = false;

        // Immediately enable the cursor light
        if (cursorLight != null)
        {
            cursorLight.SetActive(true);
        }

        // Start smooth fade to dark (intensity = 0, text color = black)
        if (currentFadeCoroutine != null) StopCoroutine(currentFadeCoroutine);
        currentFadeCoroutine = StartCoroutine(FadeToDarkness());
    }

    /// <summary>
    /// Call this method from other scripts instead of SetActive(false) to fade out smoothly!
    /// </summary>
    public void TurnOffSmoothly()
    {
        if (!gameObject.activeInHierarchy || isTurningOff) return;

        if (currentFadeCoroutine != null) StopCoroutine(currentFadeCoroutine);
        currentFadeCoroutine = StartCoroutine(FadeOutAndDeactivate());
    }

    private IEnumerator FadeToDarkness()
    {
        float startIntensity = globalLight2D != null ? globalLight2D.intensity : 0f;
        
        // Grab the exact color the text is at right now (in case we interrupt a fade)
        Color[] startColors = new Color[textsToFade.Length];
        for (int i = 0; i < textsToFade.Length; i++)
        {
            if (textsToFade[i] != null) startColors[i] = textsToFade[i].color;
        }

        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeDuration;

            // Fade the global light
            if (globalLight2D != null)
            {
                globalLight2D.intensity = Mathf.Lerp(startIntensity, 0f, t);
            }

            // Fade all text to pitch black
            for (int i = 0; i < textsToFade.Length; i++)
            {
                if (textsToFade[i] != null)
                {
                    textsToFade[i].color = Color.Lerp(startColors[i], Color.black, t);
                }
            }

            yield return null;
        }

        // Ensure everything snaps exactly to 0 / black at the end
        if (globalLight2D != null) globalLight2D.intensity = 0f;
        for (int i = 0; i < textsToFade.Length; i++)
        {
            if (textsToFade[i] != null) textsToFade[i].color = Color.black;
        }
    }

    private IEnumerator FadeOutAndDeactivate()
    {
        isTurningOff = true;

        float startIntensity = globalLight2D != null ? globalLight2D.intensity : 0f;
        
        Color[] startColors = new Color[textsToFade.Length];
        for (int i = 0; i < textsToFade.Length; i++)
        {
            if (textsToFade[i] != null) startColors[i] = textsToFade[i].color;
        }

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeDuration;

            // 1. Smoothly fade light back to original intensity
            if (globalLight2D != null)
            {
                globalLight2D.intensity = Mathf.Lerp(startIntensity, originalGlobalLightIntensity, t);
            }

            // 2. Smoothly fade text back to their original colors
            for (int i = 0; i < textsToFade.Length; i++)
            {
                if (textsToFade[i] != null)
                {
                    textsToFade[i].color = Color.Lerp(startColors[i], originalTextColors[i], t);
                }
            }

            yield return null;
        }

        // Snap to final values to be safe
        if (globalLight2D != null) globalLight2D.intensity = originalGlobalLightIntensity;
        for (int i = 0; i < textsToFade.Length; i++)
        {
            if (textsToFade[i] != null) textsToFade[i].color = originalTextColors[i];
        }

        // 3. Turn off the cursor light and deactivate
        if (cursorLight != null) cursorLight.SetActive(false);
        gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        // Safety Fallback: If SetActive(false) was called abruptly, snap everything back instantly
        if (!isTurningOff)
        {
            if (cursorLight != null) cursorLight.SetActive(false);
            if (globalLight2D != null) globalLight2D.intensity = originalGlobalLightIntensity;
            
            for (int i = 0; i < textsToFade.Length; i++)
            {
                if (textsToFade[i] != null) textsToFade[i].color = originalTextColors[i];
            }
        }
    }
}