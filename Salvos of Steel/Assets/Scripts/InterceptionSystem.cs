using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PowerupInventory))]
public class InterceptionSystem : MonoBehaviour
{
    [Header("Interception Settings")]
    public float activationWindow = 5f;
    public float cooldownDuration = 15f;

    [Header("Target Settings")]
    [Tooltip("The Transform that enemy missiles are targeting.")]
    public Transform playerTarget;

    private Camera mainCamera;
    private PowerupInventory inventory;
    private HeavyShipMovement shipMovement;
    private Player2CursorController player2Cursor;

    private bool interceptionActive = false;
    private float activationTimer = 0f;
    private float cooldownTimer = 0f;

    void Awake()
    {
        inventory = GetComponent<PowerupInventory>();
        shipMovement = GetComponent<HeavyShipMovement>();
    }

    void Start()
    {
        mainCamera = Camera.main;

        if (playerTarget == null)
            playerTarget = transform;

        if (shipMovement != null && shipMovement.playerNumber == 2)
            player2Cursor = FindAnyObjectByType<Player2CursorController>();
    }

    void Update()
    {
        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
            cooldownTimer = Mathf.Max(0f, cooldownTimer);
        }

        if (interceptionActive)
        {
            activationTimer -= Time.deltaTime;

            if (activationTimer <= 0f)
            {
                interceptionActive = false;
                activationTimer = 0f;
                Debug.Log("INTERCEPTION WINDOW CLOSED!");
            }
        }

        if (shipMovement == null)
            return;

        // PLAYER 1 — KEYBOARD AND MOUSE
        if (shipMovement.playerNumber == 1)
        {
            if (Keyboard.current == null)
                return;

            if (Keyboard.current.digit4Key.wasPressedThisFrame ||
                Keyboard.current.numpad4Key.wasPressedThisFrame)
            {
                ActivateInterception();
            }

            if (interceptionActive &&
                Mouse.current != null &&
                Mouse.current.leftButton.wasPressedThisFrame)
            {
                TryInterceptMissileAtPosition(GetMouseWorldPosition());
            }
        }

        // PLAYER 2 — CONTROLLER
        if (shipMovement.playerNumber == 2 && Gamepad.current != null)
        {
            Gamepad pad = Gamepad.current;

            // Triangle activates interception.
            if (pad.buttonNorth.wasPressedThisFrame)
            {
                ActivateInterception();
            }

            // Left bumper intercepts the missile under the cursor.
            if (interceptionActive && pad.leftShoulder.wasPressedThisFrame)
            {
                if (player2Cursor != null)
                {
                    TryInterceptMissileAtPosition(
                        player2Cursor.transform.position
                    );
                }
            }
        }
    }

    void ActivateInterception()
    {
        if (interceptionActive)
        {
            Debug.Log("INTERCEPTION SYSTEM IS ALREADY ACTIVE!");
            return;
        }

        if (cooldownTimer > 0f)
        {
            Debug.Log(
                "INTERCEPTION SYSTEM RECHARGING: " +
                cooldownTimer.ToString("F1") + "s"
            );
            return;
        }

        if (!inventory.UseInterception())
        {
            Debug.Log("NO INTERCEPTION POWERUPS AVAILABLE!");
            return;
        }

        interceptionActive = true;
        activationTimer = activationWindow;
        cooldownTimer = cooldownDuration;

        Debug.Log("INTERCEPTION ACTIVATED!");
    }

    Vector2 GetMouseWorldPosition()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        if (mainCamera == null || Mouse.current == null)
            return Vector2.zero;

        Vector3 mousePosition = Mouse.current.position.ReadValue();
        Vector3 worldPosition =
            mainCamera.ScreenToWorldPoint(mousePosition);

        return new Vector2(worldPosition.x, worldPosition.y);
    }

    void TryInterceptMissileAtPosition(Vector2 worldPosition)
    {
        Collider2D[] hits = Physics2D.OverlapPointAll(worldPosition);

        int interceptedCount = 0;

        foreach (Collider2D hit in hits)
        {
            MissileProjectile missile =
                hit.GetComponentInParent<MissileProjectile>();

            if (missile == null)
                continue;

            if (!missile.IsTargeting(playerTarget))
                continue;

            missile.PermanentlyDisableGuidance();
            interceptedCount++;
        }

        if (interceptedCount > 0)
        {
            Debug.Log(
                "INTERCEPTED " + interceptedCount +
                " ENEMY MISSILE(S)!"
            );
        }
        else
        {
            Debug.Log("NO INCOMING ENEMY MISSILES SELECTED!");
        }
    }
}
