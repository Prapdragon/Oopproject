using UnityEngine;

using UnityEngine.InputSystem;



public class CursorReu : MonoBehaviour

{

    private Camera mainCamera;

    private Rigidbody2D rb; // Use 'Rigidbody' instead if this is a 3D game



    void Start()

    {

        mainCamera = Camera.main;

       

        // Grab the Rigidbody attached to this GameObject

        rb = GetComponent<Rigidbody2D>();

    }



    // Notice we changed Update to FixedUpdate!

    // Anything dealing with physics should happen in FixedUpdate.

    void FixedUpdate()

    {

        if (Mouse.current == null) return;



        Vector2 mousePos = Mouse.current.position.ReadValue();



        Vector3 screenPosWithZ = new Vector3(

            mousePos.x,

            mousePos.y,

            mainCamera.WorldToScreenPoint(transform.position).z

        );



        Vector3 mouseWorldPosition = mainCamera.ScreenToWorldPoint(screenPosWithZ);



        // Instead of transform.position, we tell the physics engine to move it

        rb.MovePosition(mouseWorldPosition);

    }

} 

