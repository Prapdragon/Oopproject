using UnityEngine;
using UnityEngine.InputSystem;

public class FollowMousePhysics : MonoBehaviour
{
    private Camera mainCamera;
    private Rigidbody2D rb;
    private Vector2 targetPosition;
    
    private bool isMouseMoving;

    [Header("Heaviness Settings")]
    [Tooltip("How hard the object tries to pull towards the mouse.")]
    // [SerializeField] keeps it in the Inspector, 'private' blocks other scripts
    [SerializeField] private float pullStrength = 50f; 
    
    [Tooltip("How hard the object is constantly pulled downward.")]
    [SerializeField] private float downwardForce = 20f; 

    void Start()
    {
        mainCamera = Camera.main;
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Mouse.current == null) return;

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Vector3 screenPosWithZ = new Vector3(
            mousePos.x,
            mousePos.y,
            mainCamera.WorldToScreenPoint(transform.position).z
        );

        targetPosition = mainCamera.ScreenToWorldPoint(screenPosWithZ);

        float distanceToMouse = Vector2.SqrMagnitude(targetPosition - rb.position);
        
        isMouseMoving = distanceToMouse > 0.1f; 
    }

    void FixedUpdate()
    {
        rb.AddForce(Vector2.down * downwardForce);

        if (isMouseMoving)
        {
            Vector2 directionToMouse = targetPosition - rb.position;
            rb.AddForce(directionToMouse.normalized * pullStrength);
        }
    }
}