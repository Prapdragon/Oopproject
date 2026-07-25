using UnityEngine;

public class ConstantSpinner : MonoBehaviour
{
    [Tooltip("Rotation speed in degrees per second for each axis (X, Y, Z).")]
    public Vector3 rotationSpeed = new Vector3(0f, 0f, 100f);

    // Update is called once per frame
    void Update()
    {
        // Rotate the object around its local axes
        transform.Rotate(rotationSpeed * Time.deltaTime);
    }
}