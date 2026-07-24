using System.Collections;
using UnityEngine;

public class ObjectSlider : MonoBehaviour
{
    [Header("Slide Settings")]
    [Tooltip("How long the slide should take in seconds.")]
    public float slideDuration = 1.0f;

    [Tooltip("Curve to control the easing of the slide. Default is ease-in-out.")]
    public AnimationCurve slideCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [Header("Auto Slide On Enable")]
    [Tooltip("Check this to make the object slide automatically when the GameObject is turned on.")]
    public bool slideOnEnable = true;

    [Tooltip("The position the object will slide to when it gets activated.")]
    public Vector3 enableTargetPosition;

    // Keeps track of the active coroutine so we can interrupt it if a new slide starts
    private Coroutine currentSlideCoroutine;

    // This is called by Unity the exact frame this GameObject is set active (e.g. gameObject.SetActive(true))
    private void OnEnable()
    {
        if (slideOnEnable)
        {
            SlideTo(enableTargetPosition);
        }
    }

    /// <summary>
    /// Call this method from another script, or a UI Button, to move the object.
    /// </summary>
    /// <param name="targetPosition">The exact Vector3 coordinate to slide to.</param>
    public void SlideTo(Vector3 targetPosition)
    {
        // Stop the object if it is currently in the middle of another slide
        if (currentSlideCoroutine != null)
        {
            StopCoroutine(currentSlideCoroutine);
        }

        // Start the new slide
        currentSlideCoroutine = StartCoroutine(SlideRoutine(targetPosition));
    }

    private IEnumerator SlideRoutine(Vector3 targetPosition)
    {
        Vector3 startPosition = transform.position;
        float elapsedTime = 0f;

        while (elapsedTime < slideDuration)
        {
            elapsedTime += Time.deltaTime;
            
            // Calculate how far along the duration we are (0.0 to 1.0)
            float percentageComplete = elapsedTime / slideDuration;

            // Evaluate the curve to get a smooth transition value
            float easeValue = slideCurve.Evaluate(percentageComplete);

            // Move the object
            transform.position = Vector3.Lerp(startPosition, targetPosition, easeValue);

            // Wait until the next frame before continuing the loop
            yield return null;
        }

        // Snap exactly to the target at the very end to prevent floating point inaccuracies
        transform.position = targetPosition;
        currentSlideCoroutine = null;
    }
}