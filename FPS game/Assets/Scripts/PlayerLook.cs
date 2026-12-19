using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerLook : MonoBehaviour
{
 public float mouseSensitivity = 50f;
 public Transform cam;

 private float xRotation = 0f;
 private Vector2 lookInput;
 private Vector2 currentLook;
 public float smoothTime = 0.05f;
 private Vector2 lookVelocity;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        //hello world
    }


    void Update()
    {
        HandleMouseLook();
    }

    public void OnLook(InputValue value)
    {
        lookInput = value.Get<Vector2>();
    }
//Handles mouse look input and applies it to the camera and player rotation. It smooths the input for a more natural feel and clamps the vertical rotation to prevent flipping over.
    void HandleMouseLook()
    {
      //  Debug.Log("Mouse Look Input: " + lookInput);
    currentLook = Vector2.SmoothDamp(
        currentLook,
        lookInput,
        ref lookVelocity,
        smoothTime
    );
    float mouseX = currentLook.x * mouseSensitivity * Time.deltaTime;
    float mouseY = currentLook.y * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90, 90);

        cam.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);

    
    }
}
