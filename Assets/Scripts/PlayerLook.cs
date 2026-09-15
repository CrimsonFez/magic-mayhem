using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerLook : MonoBehaviour
{
    public float mouseSensitivity = 50f;
    public Transform cam;
    
    private float xRotation = 0f;
    private Vector2 lookInput;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // lock cursor to center of screen
        // without this the cursor would hit the edge of the screen and you wouldn't be able to rotate the camera anymore
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        HandleMouseLook();
    }

    public void OnLook(InputValue value)
    {
        this.lookInput = value.Get<Vector2>();
    }

    void HandleMouseLook()
    {
        // multiply by time since last update (frame) to make mouse sensitivity independent from update rate
        float mouseX = lookInput.x * mouseSensitivity * Time.deltaTime;
        float mouseY = lookInput.y * mouseSensitivity * Time.deltaTime;

        // need to invert y axis because mouse coordinate systema and unity coordinate system aren't the same
        this.xRotation -= mouseY;
        
        // limit vertical angle
        this.xRotation = Mathf.Clamp(this.xRotation, -89f, 89f);

        // apply pitch to camera
        this.cam.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        // apply rotation to player body
        // the transform variable is inherited from MonoBehaviour
        this.transform.Rotate(Vector3.up * mouseX);
    }
}
