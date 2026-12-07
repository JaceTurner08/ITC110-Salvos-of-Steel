using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerHealth))]
[RequireComponent(typeof(PowerupInventory))]
public class ShipRepairSystem : MonoBehaviour
{
    [Header("Repair Settings")]
    public float repairDuration = 10f;
    public float repairPercentage = 0.30f;
    public float cooldownDuration = 15f;

    private PlayerHealth playerHealth;
    private HeavyShipMovement shipMovement;
    private PowerupInventory inventory;

    private bool isRepairing = false;
    private bool isOnCooldown = false;

    private float repairTimer = 0f;
    private float cooldownTimer = 0f;

    private float totalRepairAmount = 0f;
    private float repairAmountApplied = 0f;

    void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();
        shipMovement = GetComponent<HeavyShipMovement>();
        inventory = GetComponent<PowerupInventory>();

        if (shipMovement == null)
        {
            Debug.LogError("ShipRepairSystem cannot find HeavyShipMovement!");
        }
    }

    void Update()
    {
        if (shipMovement == null)
            return;

        // Handle cooldown for both players.
        if (isOnCooldown)
        {
            cooldownTimer -= Time.deltaTime;

            if (cooldownTimer <= 0f)
            {
                cooldownTimer = 0f;
                isOnCooldown = false;

                Debug.Log("PLAYER " + shipMovement.playerNumber +
                          " REPAIR SYSTEM READY!");
            }

            return;
        }

        // PLAYER 1: Keyboard R
        if (shipMovement.playerNumber == 1)
        {
            if (isRepairing)
            {
                UpdateRepair();
                return;
            }

            if (Keyboard.current != null &&
                Keyboard.current.rKey.wasPressedThisFrame)
            {
                ActivateRepair();
            }
        }

        // PLAYER 2: Hold controller LEFT TRIGGER
        else if (shipMovement.playerNumber == 2)
        {
            bool triggerHeld =
                Gamepad.current != null &&
                Gamepad.current.leftTrigger.ReadValue() > 0.5f;

            if (triggerHeld)
            {
                if (!isRepairing)
                    ActivateRepair();

                if (isRepairing)
                    UpdateRepair();
            }
            else if (isRepairing)
            {
                isRepairing = false;
                inventory.StopRepairLoop();

                Debug.Log("PLAYER 2 REPAIR STOPPED!");
            }
        }
    }

    void ActivateRepair()
    {
        if (playerHealth.currentHealth >= playerHealth.maxHealth)
        {
            Debug.Log("SHIP HEALTH IS ALREADY FULL!");
            return;
        }

        isRepairing = true;
        repairTimer = repairDuration;

        totalRepairAmount =
            playerHealth.maxHealth * repairPercentage;

        totalRepairAmount = Mathf.Min(
            totalRepairAmount,
            playerHealth.maxHealth - playerHealth.currentHealth
        );

        repairAmountApplied = 0f;

        // Start looping repair sound.
        inventory.StartRepairLoop();

        Debug.Log("PLAYER " + shipMovement.playerNumber +
                  " SHIP REPAIR ACTIVATED!");
    }

    void UpdateRepair()
    {
        repairTimer -= Time.deltaTime;

        float elapsed =
            repairDuration - Mathf.Max(repairTimer, 0f);

        float targetRepairAmount =
            totalRepairAmount *
            (elapsed / repairDuration);

        int repairThisFrame = Mathf.FloorToInt(
            targetRepairAmount - repairAmountApplied
        );

        if (repairThisFrame > 0)
        {
            playerHealth.currentHealth = Mathf.Min(
                playerHealth.currentHealth + repairThisFrame,
                playerHealth.maxHealth
            );

            repairAmountApplied += repairThisFrame;
        }

        if (repairTimer <= 0f)
        {
            int remainingRepair = Mathf.RoundToInt(
                totalRepairAmount - repairAmountApplied
            );

            playerHealth.currentHealth = Mathf.Min(
                playerHealth.currentHealth + remainingRepair,
                playerHealth.maxHealth
            );

            isRepairing = false;
            inventory.StopRepairLoop();

            isOnCooldown = true;
            cooldownTimer = cooldownDuration;

            Debug.Log("PLAYER " + shipMovement.playerNumber +
                      " REPAIR COMPLETE! " +
                      cooldownDuration + " SECOND COOLDOWN STARTED!");
        }
    }

    private void OnDisable()
    {
        if (inventory != null)
            inventory.StopRepairLoop();
    }
}
