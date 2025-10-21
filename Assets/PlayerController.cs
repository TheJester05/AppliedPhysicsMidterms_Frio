using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float speed = 6f;
    public float mouseSensitivity = 2f;
    public Transform cam; // assign main camera
    private CharacterController cc;
    private float verticalVel = 0f;
    public float gravity = -9.81f;

    float xRotation = 0f;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // mouse look
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -85f, 85f);

        if (cam) cam.localEulerAngles = Vector3.right * xRotation;
        transform.Rotate(Vector3.up * mouseX);

        // movement
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        Vector3 move = transform.right * x + transform.forward * z;
        move *= speed;

        if (cc.isGrounded) verticalVel = -1f; // keep grounded
        else verticalVel += gravity * Time.deltaTime;
        move.y = verticalVel;

        cc.Move(move * Time.deltaTime);
    }
}
