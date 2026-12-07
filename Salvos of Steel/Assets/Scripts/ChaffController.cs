
using UnityEngine;
using UnityEngine.InputSystem;

public class ChaffController : MonoBehaviour
{
    [Header("Chaff Settings")]
    public float guidanceDisruptionDuration = 5f;
    public float cooldownDuration = 12f;

    [Header("Controller Settings")]
    public float triggerThreshold = 0.5f;

    [Header("Chaff Effect")]
    public GameObject chaffEffectPrefab;
    public float effectDuration = 0.6f;

    private float nextChaffTime = 0f;

    private HeavyShipMovement shipMovement;

    void Awake()
    {
        shipMovement = GetComponent<HeavyShipMovement>();
    }

    void Update()
    {
        if (shipMovement == null)
            return;

        // PLAYER 1: SPACEBAR ONLY
        if (shipMovement.playerNumber == 1)
        {
            if (Keyboard.current != null &&
                Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                TryDeployChaff();
            }
        }

        // PLAYER 2: RIGHT TRIGGER (RT / R2) ONLY
        else if (shipMovement.playerNumber == 2)
        {
            if (Gamepad.current != null &&
                Gamepad.current.rightTrigger.wasPressedThisFrame)
            {
                TryDeployChaff();
            }
        }
    }

    void TryDeployChaff()
    {
        if (Time.time >= nextChaffTime)
        {
            DeployChaff();
        }
        else
        {
            float remaining = nextChaffTime - Time.time;

            Debug.Log(
                "Chaff recharging: " +
                remaining.ToString("F1") +
                " seconds remaining."
            );
        }
    }

    void DeployChaff()
    {
        // Start this ship's cooldown immediately.
        nextChaffTime = Time.time + cooldownDuration;

        Debug.Log(
            "PLAYER " + shipMovement.playerNumber +
            " CHAFF DEPLOYED!"
        );

        // Disrupt incoming big missiles.
        MissileProjectile[] bigMissiles =
            FindObjectsByType<MissileProjectile>(
                FindObjectsSortMode.None
            );

        foreach (MissileProjectile missile in bigMissiles)
        {
            if (missile.IsTargeting(transform))
            {
                missile.DisableGuidance(
                    guidanceDisruptionDuration
                );
            }
        }

        // Disrupt incoming small missiles.
        smallMissile[] smallMissiles =
            FindObjectsByType<smallMissile>(
                FindObjectsSortMode.None
            );

        foreach (smallMissile missile in smallMissiles)
        {
            if (missile.IsTargeting(transform))
            {
                missile.DisableGuidance(
                    guidanceDisruptionDuration
                );
            }
        }

        // Spawn the chaff animation.
        if (chaffEffectPrefab != null)
        {
            GameObject effect = Instantiate(
                chaffEffectPrefab,
                transform.position,
                Quaternion.identity
            );

            Destroy(effect, effectDuration);
        }
        else
        {
            Debug.LogWarning(
                "Chaff Effect Prefab is missing!"
            );
        }
    }
}
