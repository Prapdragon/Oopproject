using UnityEngine;

using UnityEngine.InputSystem;



public class FollowMousePhysics : MonoBehaviour

{

    private Camera mainCamera;

    private Rigidbody2D rb;

    private Vector2 targetPosition;

   

    // We add a boolean to track if the mouse moved this frame

    private bool isMouseMoving;



    [Header("Heaviness Settings")]

    [Tooltip("How hard the object tries to pull towards the mouse.")]

    public float pullStrength = 1500f;

   

    [Tooltip("How hard the object is constantly pulled downward.")]

    public float downwardForce = 800f;



    void Start()

    {

        mainCamera = Camera.main;

        rb = GetComponent<Rigidbody2D>();

    }



    void Update()

    {

        if (Mouse.current == null) return;



        // 1. Check how much the mouse moved this frame

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

       

        // We use a small threshold (0.1) so tiny vibrations on your desk don't count as movement.

        // sqrMagnitude is just a fast way to check distance in Unity.

        isMouseMoving = mouseDelta.sqrMagnitude > 0.1f;



        // 2. Read position as usual

        Vector2 mousePos = Mouse.current.position.ReadValue();

        Vector3 screenPosWithZ = new Vector3(

            mousePos.x,

            mousePos.y,

            mainCamera.WorldToScreenPoint(transform.position).z

        );



        targetPosition = mainCamera.ScreenToWorldPoint(screenPosWithZ);

    }



    void FixedUpdate()
    {
        // 1. Constant force pulling down (This ALWAYS happens)
        rb.AddForce(Vector2.down * downwardForce * Time.fixedDeltaTime);

        // 2. Force pulling toward the mouse (This ONLY happens if moving)
        if (isMouseMoving)
        {
            Vector2 directionToMouse = targetPosition - rb.position;
            
            // FIX: Use .normalized so the distance doesn't multiply the force!
            rb.AddForce(directionToMouse.normalized * pullStrength * Time.fixedDeltaTime);
        }
    }

}