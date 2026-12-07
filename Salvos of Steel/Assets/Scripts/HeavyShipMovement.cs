using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class HeavyShipMovement : MonoBehaviour
{
    [Header("Movement")]
    public float acceleration = 2f;
    public float maxForwardSpeed = 8f;
    public float maxReverseSpeed = 3f;
    public float naturalDeceleration = 0.5f;

    [Header("Turning")]
    public float turnSpeed = 45f;

    [Header("Island Collision")]
    public float collisionSpeed = 0.4f;

    [Header("Emergency Fuel")]
    public float fuelBoostMultiplier = 1.35f;
    public float fuelBoostDuration = 10f;

    [Header("Controller Settings")]
    [Range(0f, 1f)]
    public float controllerDeadzone = 0.2f;

    [Header("Player Assignment")]
    public int playerNumber = 1;

    private Rigidbody2D rb;
    private PowerupInventory inventory;

    private float currentSpeed = 0f;
    private bool touchingObstacle;
    private Vector2 obstacleNormal;

    private bool fuelBoostActive = false;
    private float fuelBoostEndTime;
    // PUBLIC HUD PROPERTIES
    public float CurrentSpeed => currentSpeed;
    public bool FuelBoostActive => fuelBoostActive;
    public float FuelBoostDuration => fuelBoostDuration;

    public float FuelBoostTimeRemaining =>
        fuelBoostActive
            ? Mathf.Max(0f, fuelBoostEndTime - Time.time)
            : 0f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        inventory = GetComponent<PowerupInventory>();

        Debug.Log(gameObject.name + " | Player Number: " + playerNumber);
        Debug.Log("Gamepads detected: " + Gamepad.all.Count);

        foreach (Gamepad pad in Gamepad.all)
        {
            Debug.Log("Detected Controller: " + pad.name);
        }
    }

    void Update()
    {
        // PLAYER 1 — KEYBOARD
        if (playerNumber == 1 && Keyboard.current != null)
        {
            if (Keyboard.current.digit1Key.wasPressedThisFrame ||
                Keyboard.current.numpad1Key.wasPressedThisFrame)
            {
                ActivateEmergencyFuel();
            }
        }

        // PLAYER 2 — CONTROLLER
        if (playerNumber == 2 && Gamepad.current != null)
        {
            if (Gamepad.current.buttonSouth.wasPressedThisFrame)
            {
                ActivateEmergencyFuel();
            }
        }
    }

    void ActivateEmergencyFuel()
    {
        // Don't activate if already boosted.
        if (fuelBoostActive)
        {
            Debug.Log("Emergency Fuel is already active!");
            return;
        }

        // Check whether the player has Emergency Fuel.
        if (inventory == null || !inventory.UseEmergencyFuel())
        {
            Debug.Log("No Emergency Fuel available!");
            return;
        }

        // Start the temporary performance boost.
        StartCoroutine(EmergencyFuelBoost());
    }

    IEnumerator EmergencyFuelBoost()
    {
        fuelBoostActive = true;
        fuelBoostEndTime = Time.time + fuelBoostDuration;

        Debug.Log("EMERGENCY FUEL ACTIVATED!");

        yield return new WaitForSeconds(fuelBoostDuration);

        fuelBoostActive = false;
        fuelBoostEndTime = 0f;

        Debug.Log("Emergency Fuel boost has expired.");
    }

    void FixedUpdate()
    {
        bool forwardPressed = false;
        bool reversePressed = false;
        float turnInput = 0f;

        // PLAYER 1 — KEYBOARD ONLY
        if (playerNumber == 1 && Keyboard.current != null)
        {
            forwardPressed = Keyboard.current.wKey.isPressed;
            reversePressed = Keyboard.current.sKey.isPressed;

            if (Keyboard.current.aKey.isPressed)
                turnInput = -1f;

            if (Keyboard.current.dKey.isPressed)
                turnInput = 1f;
        }

        // PLAYER 2 — CONTROLLER ONLY
        if (playerNumber == 2 && Gamepad.current != null)
        {
            Gamepad pad = Gamepad.current;

            // Left stick movement
            float stickY = pad.leftStick.y.ReadValue();
            float stickX = pad.leftStick.x.ReadValue();

            if (stickY > 0.2f)
                forwardPressed = true;
            else if (stickY < -0.2f)
                reversePressed = true;

            if (stickX < -0.2f)
                turnInput = -1f;
            else if (stickX > 0.2f)
                turnInput = 1f;

            // D-pad alternative movement
            if (pad.dpad.up.isPressed)
                forwardPressed = true;

            if (pad.dpad.down.isPressed)
                reversePressed = true;

            if (pad.dpad.left.isPressed)
                turnInput = -1f;

            if (pad.dpad.right.isPressed)
                turnInput = 1f;
        }

        // Prevent combined keyboard/controller steering
        // from exceeding normal steering input.
        turnInput = Mathf.Clamp(turnInput, -1f, 1f);

        // Determine movement performance.
        float performanceMultiplier =
            fuelBoostActive ? fuelBoostMultiplier : 1f;

        float boostedAcceleration =
            acceleration * performanceMultiplier;

        float boostedForwardSpeed =
            maxForwardSpeed * performanceMultiplier;

        float boostedReverseSpeed =
            maxReverseSpeed * performanceMultiplier;

        float boostedTurnSpeed =
            turnSpeed * performanceMultiplier;

        // Accelerate forward or backward.
        if (forwardPressed && !reversePressed)
        {
            currentSpeed +=
                boostedAcceleration * Time.fixedDeltaTime;
        }
        else if (reversePressed && !forwardPressed)
        {
            currentSpeed -=
                boostedAcceleration * Time.fixedDeltaTime;
        }
        else
        {
            currentSpeed = Mathf.MoveTowards(
                currentSpeed,
                0f,
                naturalDeceleration * Time.fixedDeltaTime
            );
        }

        // Clamp speed to forward and reverse limits.
        currentSpeed = Mathf.Clamp(
            currentSpeed,
            -boostedReverseSpeed,
            boostedForwardSpeed
        );

        // If pushing into an obstacle, nearly stop forward movement.
        if (touchingObstacle && currentSpeed > 0f)
        {
            Vector2 forward = transform.up;

            if (Vector2.Dot(forward, obstacleNormal) < -0.01f)
            {
                currentSpeed = Mathf.Min(
                    currentSpeed,
                    collisionSpeed
                );
            }
        }

        // Turn using keyboard or controller.
        float turnAmount =
            -turnInput * boostedTurnSpeed * Time.fixedDeltaTime;

        rb.MoveRotation(rb.rotation + turnAmount);

        // Move in the direction the ship faces.
        Vector2 movement =
            currentSpeed * Time.fixedDeltaTime * (Vector2)transform.up;

        rb.MovePosition(rb.position + movement);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        touchingObstacle = false;

        for (int i = 0; i < collision.contactCount; i++)
        {
            ContactPoint2D contact = collision.GetContact(i);

            Vector2 normal = contact.normal;

            if (Vector2.Dot((Vector2)transform.up, normal) < -0.01f)
            {
                touchingObstacle = true;
                obstacleNormal = normal;
                break;
            }
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        touchingObstacle = false;
    }
}