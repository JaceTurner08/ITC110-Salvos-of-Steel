using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

[RequireComponent(typeof(PowerupInventory))]
public class AirstrikeController : MonoBehaviour
{
    [Header("Airstrike Prefabs")]
    public GameObject targetingCirclePrefab;
    public GameObject airplanePrefab;
    public GameObject explosionPrefab;

    [Header("Airstrike Timing")]
    public float planeArrivalDelay = 6f;
    public float planeFlightDuration = 1.5f;
    public float explosionDelay = 0.5f;
    public float explosionAnimationDuration = 2f;

    private PowerupInventory inventory;
    private HeavyShipMovement shipMovement;
    private Player2CursorController player2Cursor;

    private GameObject targetingCircle;

    private bool targetingActive = false;
    private bool airstrikeInProgress = false;

    private Vector3 selectedStrikePosition;

    void Awake()
    {
        inventory = GetComponent<PowerupInventory>();
        shipMovement = GetComponent<HeavyShipMovement>();
    }

    void Start()
    {
        if (shipMovement != null && shipMovement.playerNumber == 2)
        {
            player2Cursor = FindAnyObjectByType<Player2CursorController>();

            if (player2Cursor == null)
            {
                Debug.LogError("Player2CursorController not found!");
            }
        }
    }

    void Update()
    {
        if (shipMovement == null)
            return;

        // PLAYER 1 — KEYBOARD AND MOUSE
        if (shipMovement.playerNumber == 1)
        {
            if (Keyboard.current == null || Mouse.current == null)
                return;

            if (Keyboard.current.digit2Key.wasPressedThisFrame ||
                Keyboard.current.numpad2Key.wasPressedThisFrame)
            {
                if (targetingActive)
                    CancelAirstrike();
                else if (!airstrikeInProgress)
                    ActivateAirstrike();
            }

            if (targetingActive)
            {
                UpdateTargetingCircle();

                if (Mouse.current.leftButton.wasPressedThisFrame)
                    ConfirmAirstrike();
            }
        }

        // PLAYER 2 — DUALSENSE CONTROLLER
        if (shipMovement.playerNumber == 2 && Gamepad.current != null)
        {
            Gamepad pad = Gamepad.current;

            if (targetingActive)
            {
                UpdatePlayer2TargetingCircle();

                // Cross confirms the strike location.
                if (pad.buttonSouth.wasPressedThisFrame)
                    ConfirmAirstrike();

                // D-pad Right cancels targeting.
                if (pad.dpad.right.wasPressedThisFrame)
                    CancelAirstrike();
            }
            else if (!airstrikeInProgress &&
                     pad.buttonEast.wasPressedThisFrame)
            {
                // Circle activates targeting.
                ActivateAirstrike();
            }
        }
    }

    void ActivateAirstrike()
    {
        if (inventory == null || inventory.airstrikeCount <= 0)
        {
            Debug.Log("No Airstrikes available!");
            return;
        }

        if (targetingCirclePrefab == null ||
            airplanePrefab == null ||
            explosionPrefab == null)
        {
            Debug.LogError(
                "Assign the targeting circle, airplane, and explosion prefabs!"
            );
            return;
        }

        if (!inventory.UseAirstrike())
            return;

        // Play the centralized Airstrike activation sound.

        targetingActive = true;
        targetingCircle = Instantiate(targetingCirclePrefab);

        Debug.Log("AIRSTRIKE TARGETING ACTIVATED!");
    }

    void CancelAirstrike()
    {
        if (!targetingActive)
            return;

        targetingActive = false;

        if (targetingCircle != null)
            Destroy(targetingCircle);

        targetingCircle = null;

        // Return the unused Airstrike to inventory.
        inventory.AddAirstrike();

        Debug.Log("AIRSTRIKE CANCELLED!");
    }

    void UpdateTargetingCircle()
    {
        if (Camera.main == null || targetingCircle == null ||
            Mouse.current == null)
            return;

        Vector3 mousePosition = Mouse.current.position.ReadValue();

        Vector3 worldPosition =
            Camera.main.ScreenToWorldPoint(mousePosition);

        worldPosition.z = 0f;
        targetingCircle.transform.position = worldPosition;
    }

    void UpdatePlayer2TargetingCircle()
    {
        if (targetingCircle == null || player2Cursor == null)
            return;

        Vector3 worldPosition = player2Cursor.transform.position;
        worldPosition.z = 0f;

        targetingCircle.transform.position = worldPosition;
    }

    void ConfirmAirstrike()
    {
        if (!targetingActive || targetingCircle == null)
            return;

        inventory.PlayAirstrikeActivationSound();

        selectedStrikePosition = targetingCircle.transform.position;

        targetingActive = false;

        Destroy(targetingCircle);
        targetingCircle = null;

        Debug.Log("AIRSTRIKE LOCATION CONFIRMED!");

        airstrikeInProgress = true;

        StartCoroutine(PerformAirstrike());
    }

    IEnumerator PerformAirstrike()
    {
        yield return new WaitForSeconds(planeArrivalDelay);

        Debug.Log("AIRPLANE INCOMING!");

        yield return StartCoroutine(FlyAirplane());

        Debug.Log("AIRPLANE HAS LEFT THE SCREEN!");

        yield return new WaitForSeconds(explosionDelay);

        GameObject explosion = Instantiate(
            explosionPrefab,
            selectedStrikePosition,
            Quaternion.identity
        );

        AirstrikeExplosion explosionScript =
            explosion.GetComponent<AirstrikeExplosion>();

        if (explosionScript != null)
            explosionScript.ActivateExplosion();
        else
            Debug.LogError("AirstrikeExplosion component is missing!");

        Debug.Log("AIRSTRIKE EXPLOSION!");

        Destroy(explosion, explosionAnimationDuration);

        airstrikeInProgress = false;
    }

    IEnumerator FlyAirplane()
    {
        Camera cam = Camera.main;

        if (cam == null)
        {
            Debug.LogError("Main Camera not found!");
            airstrikeInProgress = false;
            yield break;
        }

        float viewportY =
            cam.WorldToViewportPoint(selectedStrikePosition).y;

        float cameraDistance = Mathf.Abs(cam.transform.position.z);

        Vector3 startPosition = cam.ViewportToWorldPoint(
            new Vector3(1.1f, viewportY, cameraDistance)
        );

        Vector3 endPosition = cam.ViewportToWorldPoint(
            new Vector3(-0.1f, viewportY, cameraDistance)
        );

        startPosition.z = 0f;
        endPosition.z = 0f;

        GameObject airplane = Instantiate(
            airplanePrefab,
            startPosition,
            Quaternion.identity
        );

        float elapsed = 0f;
        float flightDuration = Mathf.Max(0.1f, planeFlightDuration);

        while (elapsed < flightDuration)
        {
            float progress = elapsed / flightDuration;

            airplane.transform.position = Vector3.Lerp(
                startPosition,
                endPosition,
                progress
            );

            elapsed += Time.deltaTime;
            yield return null;
        }

        airplane.transform.position = endPosition;
        Destroy(airplane);
    }
}
