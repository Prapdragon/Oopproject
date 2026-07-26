using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

[RequireComponent(typeof(AudioSource))] // Ensures there is an AudioSource attached
public class PushAndCollide : MonoBehaviour
{
    [Header("Script References")]
    public CircleCountDown countDownScript;

    [Header("Push Settings")]
    public float pushAmount = 0.5f; 
    public float pushSpeed = 10f;
    public float returnDelay = 0.1f;

    [Header("Stun Settings")]
    public float stunDuration = 2.0f;
    private bool isStunned = false;
    
    [Header("Juice - Squash & Stretch")]
    public bool enableSquash = true;
    [Tooltip("How much the object flattens when it hits the bottom. (1 = no squash, 0.5 = half size)")]
    public float squashAmountY = 0.6f; 
    private Vector3 originalScale;

    [Header("Juice - Audio")]
    public AudioSource audioSource;
    public AudioClip pushSound;
    public AudioClip hitButtonSound;
    public AudioClip hitWallSound;
    [Tooltip("Varies the pitch slightly each click so it doesn't sound repetitive.")]
    [Range(0f, 0.5f)] public float pitchRandomness = 0.15f;

    [Header("Juice - Visuals")]
    public ParticleSystem hitButtonParticles;
    public ParticleSystem hitWallParticles;

    [Header("Skill Check Bonus")]
    [Tooltip("ปกติกดโดนปุ่ม (ผ่าน Trigger 'Button') จะได้ตามค่า normalPushAmount แต่ถ้ากด Skill Check โดน (Great/Good) จะได้เพิ่มตามค่า skillCheckBonusAmount แทน ถ้ากด Skill Check พลาด (Fail) จะถูกหักตามค่า skillCheckMissPenalty")]
    public float normalPushAmount = 10f;
    public float skillCheckBonusAmount = 10f;
    public float skillCheckMissPenalty = 10f;

    private bool isPushing = false; 
    private bool hitSolidWall = false; 
    private Vector3 originalPosition;

    void Start()
    {
        originalPosition = transform.position;
        originalScale = transform.localScale;

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (Mouse.current == null) return;

        // Trigger the push if left-clicked, NOT stunned, and NOT already pushing
        if (Mouse.current.leftButton.wasPressedThisFrame && !isStunned && !isPushing)
        {
            StartCoroutine(SmoothPushRoutine());
        }
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            // Randomize the pitch slightly for a more organic feel
            audioSource.pitch = 1f + Random.Range(-pitchRandomness, pitchRandomness);
            audioSource.PlayOneShot(clip);
        }
    }

    private IEnumerator SmoothPushRoutine()
    {
        isPushing = true; 
        hitSolidWall = false; 

        PlaySound(pushSound); // Play the initial push sound

        Vector3 targetPosition = originalPosition + (Vector3.down * pushAmount);

        // 1. Move Down Smoothly
        while (Vector3.Distance(transform.position, targetPosition) > 0.001f)
        {
            if (hitSolidWall) break; 

            transform.position = Vector3.MoveTowards(transform.position, targetPosition, pushSpeed * Time.deltaTime);
            yield return null; 
        }
        
        // 2. JUICE: Squash and Stretch at the bottom of the press
        if (enableSquash)
        {
            // Flatten the Y axis, and bulge the X axis slightly to maintain "volume"
            float bulgeAmountX = 1f + (1f - squashAmountY) * 0.5f; 
            transform.localScale = new Vector3(originalScale.x * bulgeAmountX, originalScale.y * squashAmountY, originalScale.z);
        }

        // 3. Wait at the bottom
        yield return new WaitForSeconds(returnDelay);

        // Reset scale before moving back up
        if (enableSquash)
        {
            transform.localScale = originalScale;
        }

        // 4. Move Back Up Smoothly
        while (Vector3.Distance(transform.position, originalPosition) > 0.001f)
        {
            transform.position = Vector3.MoveTowards(transform.position, originalPosition, pushSpeed * Time.deltaTime);
            yield return null;
        }

        transform.position = originalPosition;
        isPushing = false; 
    }

    // ==========================================
    // COLLISION LOGIC (Solid Objects like WALLS)
    // ==========================================
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            Debug.Log("yoOO its wall");
            hitSolidWall = true; 
            
            PlaySound(hitWallSound);
            if (hitWallParticles != null) hitWallParticles.Play(); // Play dust/sparks

            if (countDownScript != null)
            {
                countDownScript.CurrentCount -= 5f;
                if (countDownScript.CurrentCount < 0) 
                {
                    countDownScript.CurrentCount = 0;
                }
            }

            if (!isStunned)
            {
                StartCoroutine(StunRoutine());
            }
        }
    }

    // ==========================================
    // TRIGGER LOGIC (Ghost Objects like BUTTONS)
    // ==========================================
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Button"))
        {
            Debug.Log("yoOO its button");
            
            PlaySound(hitButtonSound);
            if (hitButtonParticles != null) hitButtonParticles.Play(); // Play success confetti/sparks

            if (countDownScript != null)
            {
                countDownScript.CurrentCount += normalPushAmount;
                countDownScript.CurrentCount = Mathf.Clamp(countDownScript.CurrentCount, 0, countDownScript.MaxCountDown + 1);
            }
        }
    }

    /// <summary>
    /// เรียกจาก UnityEvent "On Great Success" / "On Good Success" ของ SkillCheckManager (ผูกใน Inspector)
    /// ให้รางวัลมากกว่ากดโดนปุ่มปกติ (+1) - ตามค่า skillCheckBonusAmount (ปกติ = 10)
    /// ไม่ผูกกับ "On Fail" เพราะพลาด Skill Check ไม่ควรได้แต้ม
    /// </summary>
    public void AddSkillCheckBonus()
    {
        if (countDownScript != null)
        {
            countDownScript.CurrentCount += skillCheckBonusAmount;
            countDownScript.CurrentCount = Mathf.Clamp(countDownScript.CurrentCount, 0, countDownScript.MaxCountDown + 1);
        }

        // ใช้ juice ชุดเดียวกับตอนกดโดนปุ่มปกติ
        PlaySound(hitButtonSound);
        if (hitButtonParticles != null) hitButtonParticles.Play();
    }

    /// <summary>
    /// เรียกจาก UnityEvent "On Fail" ของ SkillCheckManager (ผูกใน Inspector)
    /// กด Skill Check พลาด -> หักแต้มตามค่า skillCheckMissPenalty (ปกติ = 10)
    /// </summary>
    public void SubtractSkillCheckMiss()
    {
        if (countDownScript != null)
        {
            countDownScript.CurrentCount -= skillCheckMissPenalty;
            countDownScript.CurrentCount = Mathf.Clamp(countDownScript.CurrentCount, 0, countDownScript.MaxCountDown + 1);
        }

        // ใช้ juice ชุดเดียวกับตอนชนกำแพง (โดนโทษ)
        PlaySound(hitWallSound);
        if (hitWallParticles != null) hitWallParticles.Play();
    }

    private IEnumerator StunRoutine()
    {
        isStunned = true;
        
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.color = Color.red;

        yield return new WaitForSeconds(stunDuration);

        isStunned = false;
        
        if (sr != null) sr.color = Color.white; 
    }
}