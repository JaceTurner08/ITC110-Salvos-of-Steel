using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHUDController : MonoBehaviour
{
    [Header("Player Identification")]
    public int playerNumber = 1;

    [Header("Health HUD")]
    public TMP_Text healthLabel;
    public Slider healthBar;

    [Header("Speed HUD")]
    public TMP_Text speedLabel;

    [Header("Missile HUD")]
    public TMP_Text bigMissileLabel;
    public TMP_Text smallMissileLabel;

    [Header("Target Lock HUD")]
    public TMP_Text targetLockLabel;

    [Header("Powerup HUD")]
    public TMP_Text powerupLabel;

    private PlayerHealth playerHealth;
    private HeavyShipMovement shipMovement;
    private MissileTargetingSystem missileSystem;
    private PowerupInventory powerupInventory;

    public void Initialize(GameObject playerShip)
    {
        if (playerShip == null)
        {
            Debug.LogError("Player " + playerNumber + " HUD received no ship!");
            return;
        }

        playerHealth = playerShip.GetComponent<PlayerHealth>();
        shipMovement = playerShip.GetComponent<HeavyShipMovement>();
        missileSystem = playerShip.GetComponent<MissileTargetingSystem>();
        powerupInventory = playerShip.GetComponent<PowerupInventory>();

        if (playerHealth == null)
            Debug.LogError("Player " + playerNumber + " ship has no PlayerHealth!");

        if (shipMovement == null)
            Debug.LogError("Player " + playerNumber + " ship has no HeavyShipMovement!");

        if (missileSystem == null)
            Debug.LogError("Player " + playerNumber + " ship has no MissileTargetingSystem!");

        if (powerupInventory == null)
            Debug.LogError("Player " + playerNumber + " ship has no PowerupInventory!");
    }

    private void Update()
    {
        UpdateHealth();
        UpdateSpeed();
        UpdateMissiles();
        UpdateTargetLock();
        UpdatePowerups();
    }

    private void UpdateHealth()
    {
        if (playerHealth == null)
            return;

        float healthPercentage = playerHealth.maxHealth > 0
            ? Mathf.Clamp01((float)playerHealth.currentHealth / playerHealth.maxHealth)
            : 0f;

        if (healthBar != null)
            healthBar.value = healthPercentage;

        if (healthLabel != null)
        {
            healthLabel.text = "PLAYER " + playerNumber + " - HULL INTEGRITY: " + playerHealth.currentHealth + " / " + playerHealth.maxHealth;
        }
    }

    private void UpdateSpeed()
    {
        if (shipMovement == null || speedLabel == null)
            return;

        speedLabel.text = "SPEED: " + shipMovement.CurrentSpeed.ToString("0.0");
    }

    private void UpdateMissiles()
    {
        if (missileSystem == null)
            return;

        if (bigMissileLabel != null)
        {
            string status = missileSystem.BigMissileReloading ? " - RELOADING: " + missileSystem.BigReloadTimeRemaining.ToString("F1") + "s" : "";

            bigMissileLabel.text = "BIG MISSILES: " + missileSystem.BigMissilesRemaining + " / " + missileSystem.BigMissileCapacity + status;
        }

        if (smallMissileLabel != null)
        {
            string status = missileSystem.SmallMissileReloading ? " - RELOADING: " + missileSystem.SmallReloadTimeRemaining.ToString("F1") + "s" : "";

            smallMissileLabel.text = "SMALL MISSILES: " + missileSystem.SmallMissilesRemaining + " / " + missileSystem.SmallMissileCapacity + status;
        }
    }

    private void UpdateTargetLock()
    {
        if (missileSystem == null || targetLockLabel == null)
            return;

        if (missileSystem.CurrentTarget == null)
        {
            targetLockLabel.text = "TARGET: NONE";
        }
        else if (missileSystem.TargetLocked)
        {
            targetLockLabel.text = "TARGET LOCKED: " + missileSystem.CurrentTarget.name;
        }
        else
        {
            targetLockLabel.text = "LOCKING: " + missileSystem.CurrentLockTime.ToString("F1") + " / " + missileSystem.LockOnDuration.ToString("F1") + "s";
        }
    }

    private void UpdatePowerups()
    {
        if (powerupInventory == null || powerupLabel == null)
            return;

        powerupLabel.text = "POWERUPS\n" + "Fuel: " + powerupInventory.emergencyFuelCount + "\n" + "Airstrike: " + powerupInventory.airstrikeCount + "\n" + "Smoke: " + powerupInventory.smokeScreenCount + "\n" + "Interception: " + powerupInventory.interceptionCount + "\n" + "Railgun: " + powerupInventory.railgunCount;
    }
}
