
using UnityEngine;
using UnityEngine.InputSystem;

public class Player2CursorController : MonoBehaviour
{
    [Header("Cursor Movement")]
    public float cursorSpeed = 800f;
    public float deadzone = 0.2f;

    [Header("References")]
    public Camera mainCamera;
    public Transform player1Target;

    [Header("Target Detection")]
    public float targetingRadius = 0.2f;

    private Vector2 screenPosition;
    private bool isLockedOn;
    private Transform lockedTarget;

    public bool IsLockedOn => isLockedOn;
    public Transform LockedTarget => lockedTarget;

    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        if (mainCamera != null)
        {
            screenPosition =
                mainCamera.WorldToScreenPoint(transform.position);
        }
    }

    void Update()
    {
        if (Gamepad.current == null || mainCamera == null)
        {
            UpdateHoveredTarget(null);
            return;
        }

        Gamepad pad = Gamepad.current;

        // RIGHT STICK - Move cursor.
        Vector2 stick = pad.rightStick.ReadValue();

        if (stick.magnitude > deadzone)
        {
            screenPosition +=
                stick * cursorSpeed * Time.deltaTime;
        }

        screenPosition.x = Mathf.Clamp(
            screenPosition.x, 0f, Screen.width);

        screenPosition.y = Mathf.Clamp(
            screenPosition.y, 0f, Screen.height);

        UpdateWorldPosition();

        // AUTOMATIC TARGETING - Check what the cursor is hovering over.
        Transform target = FindHoverTarget();

        UpdateHoveredTarget(target);
    }

    void UpdateHoveredTarget(Transform target)
    {
        if (lockedTarget != target)
        {
            if (target != null)
            {
                Debug.Log("Player 2 targeting: " + target.name);
            }
            else if (lockedTarget != null)
            {
                Debug.Log("Player 2 stopped targeting.");
            }
        }

        lockedTarget = target;
        isLockedOn = lockedTarget != null;
    }

    void UpdateWorldPosition()
    {
        float cameraDistance = Mathf.Abs(
            mainCamera.transform.position.z - transform.position.z
        );

        Vector3 worldPosition = mainCamera.ScreenToWorldPoint(
            new Vector3(
                screenPosition.x,
                screenPosition.y,
                cameraDistance
            )
        );

        worldPosition.z = transform.position.z;
        transform.position = worldPosition;
    }


    Transform FindHoverTarget()
    {
        if (player1Target == null)
            return null;

        // Search a larger area around Player 2's cursor.
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position,
            targetingRadius
        );

        // First check Player 1's helicopter.
        foreach (Collider2D hit in hits)
        {
            HelicopterHealth helicopter =
                hit.GetComponentInParent<HelicopterHealth>();

            if (helicopter == null)
                continue;

            HelicopterController controller =
                helicopter.GetComponentInParent<HelicopterController>();

            if (controller != null &&
                controller.Owner != null &&
                controller.Owner.root == player1Target.root)
            {
                return helicopter.transform;
            }
        }

        // Then check Player 1's ship.
        foreach (Collider2D hit in hits)
        {
            PlayerHealth player =
                hit.GetComponentInParent<PlayerHealth>();

            if (player != null &&
                player.transform.root == player1Target.root)
            {
                return player.transform;
            }
        }

        return null;
    }


    public void SetPlayer1Target(Transform target)
    {
        player1Target = target;
    }
}
