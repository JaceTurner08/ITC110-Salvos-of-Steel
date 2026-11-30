using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerHealth))]
public class ShipRepairSystem : MonoBehaviour
{
    [Header("Repair Settings")]
    public float repairDuration = 10f;
    public float repairPercentage = 0.30f;
    public float cooldownDuration = 5f;

    private PlayerHealth playerHealth;

    private bool isRepairing = false;
    private bool isOnCooldown = false;

    private float repairTimer = 0f;
    private float cooldownTimer = 0f;

    private float totalRepairAmount = 0f;
    private float repairAmountApplied = 0f;

    void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (isRepairing)
        {
            UpdateRepair();
            return;
        }

        if (isOnCooldown)
        {
            cooldownTimer -= Time.deltaTime;

            if (cooldownTimer <= 0f)
            {
                cooldownTimer = 0f;
                isOnCooldown = false;

                Debug.Log("REPAIR SYSTEM READY!");
            }

            return;
        }

        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            ActivateRepair();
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

        // Do not repair beyond maximum health.
        totalRepairAmount = Mathf.Min(
            totalRepairAmount,
            playerHealth.maxHealth - playerHealth.currentHealth
        );

        repairAmountApplied = 0f;

        Debug.Log("SHIP REPAIR ACTIVATED!");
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
            isOnCooldown = true;
            cooldownTimer = cooldownDuration;

            Debug.Log("REPAIR COMPLETE! 5 SECOND COOLDOWN STARTED!");
        }
    }

    void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 16;
        style.fontStyle = FontStyle.Bold;
        style.normal.textColor = Color.white;

        string message;

        if (isRepairing)
        {
            message = "REPAIRING: " +
                      Mathf.Max(0f, repairTimer).ToString("F1") +
                      "s";
        }
        else if (isOnCooldown)
        {
            message = "REPAIR COOLDOWN: " +
                      cooldownTimer.ToString("F1") +
                      "s";
        }
        else
        {
            message = "REPAIR READY [R]";
        }

        GUI.Label(
            new Rect(20f, 280f, 350f, 30f),
            message,
            style
        );
    }
}
