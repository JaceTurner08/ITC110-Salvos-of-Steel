using UnityEngine;
using UnityEngine.InputSystem;

public class Player2CursorController : MonoBehaviour
{
    [Header("Cursor Movement")]
    public float cursorSpeed = 800f;
    public float deadzone = 0.2f;

    [Header("Lock-On")]
    public float triggerThreshold = 0.5f;

    [Header("References")]
    public Camera mainCamera;
    public Transform player1Target;

    private Vector2 screenPosition;
    private bool isLockedOn;

    public bool IsLockedOn => isLockedOn;

    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        if (mainCamera != null)
            screenPosition = mainCamera.WorldToScreenPoint(transform.position);
    }

    void Update()
    {
        if (Gamepad.current == null || mainCamera == null)
            return;

        Gamepad pad = Gamepad.current;

        // RIGHT STICK — Move the cursor.
        Vector2 stick = pad.rightStick.ReadValue();

        if (!isLockedOn)
        {
            if (stick.magnitude > deadzone)
            {
                screenPosition += stick * cursorSpeed * Time.deltaTime;
            }

            // Keep cursor inside the screen.
            screenPosition.x = Mathf.Clamp(screenPosition.x, 0f, Screen.width);
            screenPosition.y = Mathf.Clamp(screenPosition.y, 0f, Screen.height);

            UpdateWorldPosition();
        }

        // LEFT TRIGGER — Lock onto Player 1 only while hovering over them.
        float triggerValue = pad.leftTrigger.ReadValue();

        if (triggerValue >= triggerThreshold && !isLockedOn)
        {
            if (IsHoveringPlayer1())
            {
                isLockedOn = true;
                Debug.Log("Player 2 cursor locked onto Player 1!");
            }
        }

        // Release trigger to unlock.
        if (triggerValue < triggerThreshold && isLockedOn)
        {
            isLockedOn = false;

            // Resume cursor from the current locked position.
            screenPosition = mainCamera.WorldToScreenPoint(transform.position);

            Debug.Log("Player 2 cursor unlocked.");
        }

        // While locked, follow Player 1.
        if (isLockedOn && player1Target != null)
        {
            transform.position = player1Target.position;
        }
    }

    void UpdateWorldPosition()
    {
        float cameraDistance = Mathf.Abs(
            mainCamera.transform.position.z - transform.position.z
        );

        Vector3 worldPosition = mainCamera.ScreenToWorldPoint(
            new Vector3(screenPosition.x, screenPosition.y, cameraDistance)
        );

        worldPosition.z = transform.position.z;
        transform.position = worldPosition;
    }

    bool IsHoveringPlayer1()
    {
        if (player1Target == null)
            return false;

        Collider2D[] hitColliders = Physics2D.OverlapPointAll(transform.position);

        foreach (Collider2D hit in hitColliders)
        {
            if (hit.transform == player1Target ||
                hit.transform.IsChildOf(player1Target))
            {
                return true;
            }
        }

        return false;
    }

    public void SetPlayer1Target(Transform target)
    {
        player1Target = target;
    }
}