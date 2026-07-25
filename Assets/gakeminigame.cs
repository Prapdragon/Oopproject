using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(AudioSource))]
public class FakeButtonSpawner : MonoBehaviour
{
    [Header("Button References")]
    public CircleCountDown realButton;
    public GameObject fakeButtonPrefab;

    [Header("Game Settings")]
    [Tooltip("How many full games (rounds) the player has to play.")]
    public int totalRoundsToPlay = 3;
    
    [Tooltip("How many times the buttons swap positions per round.")]
    public int swapsPerRound = 7;
    
    [Tooltip("How fast the buttons slide during a swap.")]
    public float swapDuration = 0.3f;
    
    [Tooltip("How long to wait after the player picks before shuffling again.")]
    public float pauseBetweenRounds = 0.5f;

    [Header("Slot Positions")]
    [Tooltip("Place 5 empty GameObjects here. The buttons will slide FROM the Real Button's start position TO these 5 slots.")]
    public Transform[] slotPositions = new Transform[5];
    public AnimationCurve slideCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [Header("Audio & Penalties")]
    public AudioClip correctSound;
    public AudioClip wrongSound;
    public float wrongPenaltyAmount = 10f;
    
    private AudioSource audioSource;
    private List<FakeCircleButton> spawnedFakes = new List<FakeCircleButton>();
    private List<Transform> allActiveButtons = new List<Transform>();
    
    private int currentRound = 0;
    private bool isWaitingForPick = false;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        StartShuffleGame();
    }

    public void StartShuffleGame()
    {
        if (slotPositions.Length < 5)
        {
            Debug.LogError("You must assign exactly 5 slot positions in the FakeButtonSpawner inspector!");
            return;
        }

        currentRound = 0;
        StartCoroutine(GameLoop());
    }

    private IEnumerator GameLoop()
    {
        // 1. Clean up any leftover fakes
        foreach (var fake in spawnedFakes) 
        {
            if (fake != null) Destroy(fake.gameObject);
        }
        spawnedFakes.Clear();
        allActiveButtons.Clear();

        Vector3 originalStartPos = realButton.transform.position;

        // 2. Spawn 4 Fake Buttons exactly where the real button started
        for (int i = 0; i < 4; i++)
        {
            GameObject fakeObj = Instantiate(fakeButtonPrefab, originalStartPos, Quaternion.identity);
            fakeObj.SetActive(true);
            
            FakeCircleButton fakeScript = fakeObj.GetComponent<FakeCircleButton>();
            fakeScript.realButton = realButton;
            spawnedFakes.Add(fakeScript);
        }

        // Add all 5 buttons to our master list
        allActiveButtons.Add(realButton.transform);
        foreach (var fake in spawnedFakes) allActiveButtons.Add(fake.transform);

        // Lock all buttons so they stop moving themselves during the intro
        realButton.isSlidingExternally = true;
        foreach (var fake in spawnedFakes) fake.isSlidingExternally = true;

        // 3. THE INTRO SLIDE - Distribute all 5 buttons smoothly to the 5 array slots
        float introTime = 0f;
        
        while (introTime < swapDuration)
        {
            introTime += Time.deltaTime;
            float pct = slideCurve.Evaluate(introTime / swapDuration);
            
            for (int i = 0; i < allActiveButtons.Count; i++)
            {
                allActiveButtons[i].position = Vector3.Lerp(originalStartPos, slotPositions[i].position, pct);
            }
            yield return null;
        }

        // Snap perfectly into place
        for (int i = 0; i < allActiveButtons.Count; i++)
        {
            allActiveButtons[i].position = slotPositions[i].position;
        }

        // 4. Play through the rounds
        while (currentRound < totalRoundsToPlay)
        {
            yield return StartCoroutine(ShuffleRoutine());

            // Wait until the player clicks one of the buttons
            isWaitingForPick = true;
            while (isWaitingForPick)
            {
                yield return null;
            }

            currentRound++;
            
            // Wait just a brief moment before the next round so it feels fast and responsive
            yield return new WaitForSeconds(pauseBetweenRounds); 
        }
        
        // 5. Game Over - Slide the Real Button back home AND slowly shrink/disappear the fakes
        float returnTime = 0f;
        Vector3 currentRealPos = realButton.transform.position;
        
        List<Vector3> startingScales = new List<Vector3>();
        foreach (var fake in spawnedFakes)
        {
            if (fake != null) startingScales.Add(fake.transform.localScale);
            else startingScales.Add(Vector3.zero);
        }

        while (returnTime < swapDuration)
        {
            returnTime += Time.deltaTime;
            float pct = slideCurve.Evaluate(returnTime / swapDuration);
            
            // Slide the Real Button back to its original position
            realButton.transform.position = Vector3.Lerp(currentRealPos, originalStartPos, pct);
            
            // Shrink any remaining Fake Buttons down to 0
            for (int i = 0; i < spawnedFakes.Count; i++)
            {
                if (spawnedFakes[i] != null && spawnedFakes[i].gameObject.activeSelf)
                {
                    spawnedFakes[i].transform.localScale = Vector3.Lerp(startingScales[i], Vector3.zero, pct);
                }
            }
            
            yield return null;
        }
        
        realButton.transform.position = originalStartPos;

        // Unlock real button
        realButton.originalButtonPosition = realButton.transform.position;
        realButton.targetPosition = realButton.transform.position;
        realButton.isSlidingExternally = false;

        // Cleanup Fakes
        foreach (var fake in spawnedFakes) 
        {
            if (fake != null) Destroy(fake.gameObject);
        }
        spawnedFakes.Clear();

        gameObject.SetActive(false); 
    }

    private IEnumerator ShuffleRoutine()
    {
        // Lock all buttons
        realButton.isSlidingExternally = true;
        foreach (var fake in spawnedFakes)
        {
            if (fake != null) fake.isSlidingExternally = true;
        }

        yield return new WaitForSeconds(0.5f); // Reduced wait before shuffle so it plays faster

        for (int i = 0; i < swapsPerRound; i++)
        {
            int indexA = Random.Range(0, allActiveButtons.Count);
            int indexB = Random.Range(0, allActiveButtons.Count);
            while (indexA == indexB) indexB = Random.Range(0, allActiveButtons.Count); 

            // Make sure the buttons haven't been destroyed or hidden
            Transform btnA = allActiveButtons[indexA];
            Transform btnB = allActiveButtons[indexB];
            
            if (btnA == null || btnB == null || !btnA.gameObject.activeSelf || !btnB.gameObject.activeSelf) continue;

            Vector3 positionA = btnA.position;
            Vector3 positionB = btnB.position;

            float elapsedTime = 0f;
            while (elapsedTime < swapDuration)
            {
                elapsedTime += Time.deltaTime;
                float pct = slideCurve.Evaluate(elapsedTime / swapDuration);
                
                btnA.position = Vector3.Lerp(positionA, positionB, pct);
                btnB.position = Vector3.Lerp(positionB, positionA, pct);
                
                yield return null;
            }

            btnA.position = positionB;
            btnB.position = positionA;
            
            yield return new WaitForSeconds(0.05f); 
        }

        // UPDATE HOME POSITIONS
        realButton.originalButtonPosition = realButton.transform.position;
        realButton.targetPosition = realButton.transform.position;
        realButton.isSlidingExternally = false;

        foreach (var fake in spawnedFakes) 
        {
            if (fake != null && fake.gameObject.activeSelf)
            {
                fake.originalButtonPosition = fake.transform.position;
                fake.targetPosition = fake.transform.position;
                fake.isSlidingExternally = false;
            }
        }
    }

    private void Update()
    {
        if (isWaitingForPick && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            
            // This makes the hitbox slightly bigger so you don't have to click pixel-perfect!
            Collider2D[] hits = Physics2D.OverlapCircleAll(mousePos, 0.5f);

            foreach (Collider2D hit in hits)
            {
                FakeCircleButton fakeBtn = hit.GetComponent<FakeCircleButton>();
                CircleCountDown realBtn = hit.GetComponent<CircleCountDown>();

                if (fakeBtn != null && fakeBtn.gameObject.activeSelf)
                {
                    // WRONG BUTTON CLICKED
                    realButton.CurrentCount -= wrongPenaltyAmount;
                    if (wrongSound != null) audioSource.PlayOneShot(wrongSound);
                    
                    isWaitingForPick = false; 
                    break; // Stop checking other colliders
                }
                else if (realBtn != null)
                {
                    // CORRECT BUTTON CLICKED
                    if (correctSound != null) audioSource.PlayOneShot(correctSound);
                    
                    isWaitingForPick = false; 
                    break; // Stop checking other colliders
                }
            }
        }
    }
}