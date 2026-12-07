using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PowerupInventory))]
public class SmokeScreenController : MonoBehaviour
{
    [Header("Smoke Screen Settings")]
    public GameObject smokeScreenPrefab;

    private PowerupInventory inventory;
    private HeavyShipMovement shipMovement;

    void Awake()
    {
        inventory = GetComponent<PowerupInventory>();
        shipMovement = GetComponent<HeavyShipMovement>();
    }

    void Update()
    {
        if (shipMovement == null)
            return;

        // PLAYER 1 — KEYBOARD
        if (shipMovement.playerNumber == 1 && Keyboard.current != null)
        {
            if (Keyboard.current.digit3Key.wasPressedThisFrame ||
                Keyboard.current.numpad3Key.wasPressedThisFrame)
            {
                DeploySmokeScreen();
            }
        }

        // PLAYER 2 — CONTROLLER
        if (shipMovement.playerNumber == 2 && Gamepad.current != null)
        {
            if (Gamepad.current.buttonWest.wasPressedThisFrame)
            {
                DeploySmokeScreen();
            }
        }
    }

    void DeploySmokeScreen()
    {
        if (smokeScreenPrefab == null)
        {
            Debug.LogError("Smoke Screen Prefab is missing!");
            return;
        }

        if (!inventory.UseSmokeScreen())
        {
            Debug.Log("You have no Smoke Screens available!");
            return;
        }

        Instantiate(
            smokeScreenPrefab,
            transform.position,
            Quaternion.identity
        );

        Debug.Log("SMOKE SCREEN DEPLOYED!");
    }
}
