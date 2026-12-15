
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class FirstPersonController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float gravity = -9.81f;

    [Header("Camera")]
    [SerializeField] private Transform playerCamera;
    [SerializeField] private float mouseSensitivity = 35f;

    private CharacterController controller;
    private float verticalVelocity;
    private float cameraRotationX;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        Move();
        Look();
        if (Input.GetKeyDown(KeyCode.Escape))
{
    Cursor.lockState = CursorLockMode.None;
    Cursor.visible = true;
}

if (Input.GetMouseButtonDown(0) &&
    Cursor.lockState != CursorLockMode.Locked)
{
    Cursor.lockState = CursorLockMode.Locked;
    Cursor.visible = false;
}
    }

    private void Move()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 direction =
            transform.right * horizontal +
            transform.forward * vertical;

        direction = Vector3.ClampMagnitude(direction, 1f);

        if (controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity =
            direction * moveSpeed +
            Vector3.up * verticalVelocity;

        controller.Move(velocity * Time.deltaTime);
    }

   
private void Look()
{
    float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
    float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

    // Horizontal rotation: rotate the Player
    transform.Rotate(Vector3.up * mouseX);

    // Vertical rotation: rotate the Camera
    cameraRotationX -= mouseY;
    cameraRotationX = Mathf.Clamp(cameraRotationX, -85f, 85f);

    playerCamera.localEulerAngles = new Vector3(
        cameraRotationX,
        0f,
        0f
    );
}

}
