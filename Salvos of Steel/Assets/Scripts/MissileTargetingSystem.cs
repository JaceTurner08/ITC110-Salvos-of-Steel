using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.Audio;

public class MissileTargetingSystem : MonoBehaviour
{
    [Header("Missile Prefabs")]
    public GameObject bigMissilePrefab;
    public GameObject smallMissilePrefab;

    [Header("Launch Settings")]
    public Transform missileLaunchPoint;

    [Header("Targeting Settings")]
    public float lockOnTime = 5f;
    public LayerMask enemyLayer;
    public float targetingRadius = 0.2f;

    [Header("Big Missile Settings")]
    public int maxBigMissiles = 4;
    public int maxBigMissileAmmo = 4;
    public float bigMissileDamage = 6000f;
    public float bigMissileReloadTime = 10f;

    [Header("Small Missile Settings")]
    public int maxSmallMissiles = 4;
    public int maxSmallMissileAmmo = 4;
    public float smallMissileDamage = 2500f;
    public float smallMissileReloadTime = 5f;

    [Header("Targeting UI")]
    public Vector2 uiPosition = new Vector2(20f, 100f);

    [Header("Missile Audio")]
    public AudioClip bigMissileLaunchSound;
    public AudioClip smallMissileLaunchSound;
    public AudioClip targetLockSound;
    public AudioMixerGroup missileMixerGroup;

    private int bigMissilesRemaining;
    private int smallMissilesRemaining;

    private bool bigMissileReloading;
    private bool smallMissileReloading;

    private float bigReloadTimer;
    private float smallReloadTimer;

    private Transform currentTarget;
    private float currentLockTime;
    private bool targetLocked;

    private Camera mainCamera;
    private AudioSource lockOnAudioSource;

    private HeavyShipMovement shipMovement;
    private Player2CursorController player2Cursor;
    // HUD ACCESS
    public int BigMissilesRemaining => bigMissilesRemaining;
    public int SmallMissilesRemaining => smallMissilesRemaining;

    public int BigMissileCapacity => maxBigMissileAmmo;
    public int SmallMissileCapacity => maxSmallMissileAmmo;

    public bool BigMissileReloading => bigMissileReloading;
    public bool SmallMissileReloading => smallMissileReloading;

    public float BigReloadTimeRemaining => bigReloadTimer;
    public float SmallReloadTimeRemaining => smallReloadTimer;

    public Transform CurrentTarget => currentTarget;
    public bool TargetLocked => targetLocked;
    public float CurrentLockTime => currentLockTime;
    public float LockOnDuration => lockOnTime;

    void Start()
    {
        mainCamera = Camera.main;

        shipMovement = GetComponent<HeavyShipMovement>();

        player2Cursor = FindAnyObjectByType<Player2CursorController>();

        bigMissilesRemaining = maxBigMissileAmmo;
        smallMissilesRemaining = maxSmallMissileAmmo;

        lockOnAudioSource = gameObject.AddComponent<AudioSource>();

        lockOnAudioSource.playOnAwake = false;
        lockOnAudioSource.spatialBlend = 0f;
        lockOnAudioSource.volume = 1f;

        if (shipMovement == null)
        {
            Debug.LogError("MissileTargetingSystem cannot find HeavyShipMovement!", this);
        }
    }

    void Update()
    {
        if (shipMovement == null)
            return;

        if (bigMissileReloading)
        {
            bigReloadTimer = Mathf.Max(0f, bigReloadTimer - Time.deltaTime);
        }

        if (smallMissileReloading)
        {
            smallReloadTimer = Mathf.Max(0f, smallReloadTimer - Time.deltaTime);
        }

        UpdateTargeting();

        // PLAYER 1: KEYBOARD AND MOUSE
        if (shipMovement.playerNumber == 1)
        {
            if (Mouse.current == null || !targetLocked)
                return;

            if (Mouse.current.leftButton.wasPressedThisFrame)
                FireBigMissile();

            if (Mouse.current.rightButton.wasPressedThisFrame)
                FireSmallMissile();
        }

        // PLAYER 2: CONTROLLER
        else if (shipMovement.playerNumber == 2)
        {
            if (Gamepad.current == null || !targetLocked)
                return;

            Gamepad pad = Gamepad.current;

            // Right bumper: big missiles
            if (pad.rightShoulder.wasPressedThisFrame)
                FireBigMissile();

            // Left bumper: small missiles
            if (pad.leftShoulder.wasPressedThisFrame)
                FireSmallMissile();
        }
    }

    void UpdateTargeting()
    {
        if (shipMovement.playerNumber == 1)
        {
            UpdatePlayer1Targeting();
        }
        else if (shipMovement.playerNumber == 2)
        {
            UpdatePlayer2Targeting();
        }
    }

    // PLAYER 1 TARGETS PLAYER 2 WITH THE MOUSE.

    void UpdatePlayer1Targeting()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        if (mainCamera == null || Mouse.current == null)
        {
            ResetTargeting();
            return;
        }

        Vector2 mousePosition = Mouse.current.position.ReadValue();

        float cameraDistance = Mathf.Abs(
            mainCamera.transform.position.z - transform.position.z
        );

        Vector3 worldPosition = mainCamera.ScreenToWorldPoint(
            new Vector3(mousePosition.x, mousePosition.y, cameraDistance)
        );

        Vector2 targetPosition = new Vector2(
            worldPosition.x,
            worldPosition.y
        );

        Transform newTarget = null;

        // Detect targets within the expanded cursor radius.
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            targetPosition,
            targetingRadius
        );

        // First check for an opposing helicopter.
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
                controller.Owner.root != transform.root)
            {
                newTarget = helicopter.transform;
                break;
            }
        }

        // Next check for the opposing player's ship.
        if (newTarget == null)
        {
            foreach (Collider2D hit in hits)
            {
                PlayerHealth player =
                    hit.GetComponentInParent<PlayerHealth>();

                if (player != null &&
                    player.transform.root != transform.root)
                {
                    newTarget = player.transform;
                    break;
                }
            }
        }

        // Finally check existing AI enemies.
        if (newTarget == null)
        {
            foreach (Collider2D hit in hits)
            {
                if ((enemyLayer.value &
                    (1 << hit.gameObject.layer)) == 0)
                    continue;

                EnemyHealth enemy =
                    hit.GetComponentInParent<EnemyHealth>();

                HelicopterHealth helicopter =
                    hit.GetComponentInParent<HelicopterHealth>();

                if (enemy != null)
                {
                    newTarget = enemy.transform;
                    break;
                }

                if (helicopter != null)
                {
                    newTarget = helicopter.transform;
                    break;
                }
            }
        }

        if (newTarget == null)
        {
            ResetTargeting();
            return;
        }

        ProcessTarget(newTarget, false);
    }


    // PLAYER 2 TARGETS PLAYER 1 USING THE CURSOR LOCK.
    void UpdatePlayer2Targeting()
    {
        if (player2Cursor == null)
            player2Cursor = FindAnyObjectByType<Player2CursorController>();

        if (player2Cursor == null || !player2Cursor.IsLockedOn || player2Cursor.LockedTarget == null || player2Cursor.player1Target == null)
        {
            ResetTargeting();
            return;
        }

        Transform newTarget = player2Cursor.LockedTarget;

        // Validate Player 1's ship.
        PlayerHealth player =
            newTarget.GetComponentInParent<PlayerHealth>();

        if (player != null &&
            player.transform.root == player2Cursor.player1Target.root)
        {
            ProcessTarget(player.transform, false);
            return;
        }

        // Validate Player 1's helicopter.
        HelicopterHealth helicopter =
            newTarget.GetComponentInParent<HelicopterHealth>();

        if (helicopter != null)
        {
            HelicopterController controller =
                helicopter.GetComponentInParent<HelicopterController>();

            if (controller != null &&
                controller.Owner != null &&
                controller.Owner.root == player2Cursor.player1Target.root)
            {
                ProcessTarget(helicopter.transform, false);
                return;
            }
        }

        ResetTargeting();
    }


    void ProcessTarget(Transform newTarget, bool instantLock)
    {
        // Prevent targeting when both ships are inside the same smoke circle.
        if (SmokeScreenArea.AreBothInsideSameSmoke(transform, newTarget))
        {
            ResetTargeting();
            return;
        }

        if (currentTarget != newTarget)
        {
            // Stop any previous lock-on sound immediately.
            lockOnAudioSource.Stop();

            currentTarget = newTarget;
            currentLockTime = 0f;
            targetLocked = false;

            // Start the lock-on sound from the beginning.
            if (targetLockSound != null && lockOnAudioSource != null)
            {
                lockOnAudioSource.clip = targetLockSound;
                lockOnAudioSource.loop = false;
                lockOnAudioSource.Play();
            }
        }

        // Both players must maintain targeting for the full lock-on duration.
        if (!targetLocked)
        {
            currentLockTime += Time.deltaTime;

            if (currentLockTime >= lockOnTime)
            {
                targetLocked = true;

                // Stop sound when lock is complete.
                lockOnAudioSource.Stop();

                Debug.Log("TARGET LOCKED: " + currentTarget.name);
            }
        }
    }



    void ResetTargeting()
    {
        // Immediately cut off the lock-on sound.
        if (lockOnAudioSource != null && lockOnAudioSource.isPlaying)
        {
            lockOnAudioSource.Stop();
        }

        currentTarget = null;
        currentLockTime = 0f;
        targetLocked = false;
    }


    void FireBigMissile()
    {
        if (currentTarget != null &&
            currentTarget.GetComponentInParent<HelicopterHealth>() != null)
        {
            Debug.Log("BIG MISSILES CANNOT TARGET HELICOPTERS!");
            return;
        }

        if (bigMissilesRemaining <= 0)
        {
            Debug.Log("NO BIG MISSILES AVAILABLE!");
            return;
        }

        if (bigMissilePrefab == null || missileLaunchPoint == null)
        {
            Debug.LogError("Big missile prefab or launch point is missing!");
            return;
        }

        FireMissile(
            bigMissilePrefab,
            bigMissileDamage,
            false,
            bigMissileLaunchSound
        );

        bigMissilesRemaining--;

        if (!bigMissileReloading &&
            bigMissilesRemaining < maxBigMissileAmmo)
        {
            StartCoroutine(ReloadBigMissiles());
        }
    }

    void FireSmallMissile()
    {
        if (smallMissilesRemaining <= 0)
        {
            Debug.Log("NO SMALL MISSILES AVAILABLE!");
            return;
        }

        if (smallMissilePrefab == null || missileLaunchPoint == null)
        {
            Debug.LogError("Small missile prefab or launch point is missing!");
            return;
        }

        FireMissile(
            smallMissilePrefab,
            smallMissileDamage,
            true,
            smallMissileLaunchSound
        );

        smallMissilesRemaining--;

        if (!smallMissileReloading &&
            smallMissilesRemaining < maxSmallMissileAmmo)
        {
            StartCoroutine(ReloadSmallMissiles());
        }
    }

    void FireMissile(
        GameObject missilePrefab,
        float damage,
        bool allowHelicopterDamage = false,
        AudioClip launchSound = null)
    {
        if (currentTarget == null)
            return;

        GameObject missile = Instantiate(
            missilePrefab,
            missileLaunchPoint.position,
            missileLaunchPoint.rotation
        );

        MissileProjectile projectile =
            missile.GetComponentInChildren<MissileProjectile>();

        if (projectile == null)
        {
            Debug.LogError(
                "Missile prefab is missing MissileProjectile!",
                missile
            );

            Destroy(missile);
            return;
        }

        // Enable player damage while retaining enemy/helicopter damage.
        projectile.SetTarget(
            currentTarget,
            damage,
            allowHelicopterDamage,
            true
        );

        if (GameAudioManager.Instance != null)
        {
            GameAudioManager.Instance.PlaySound(
                launchSound,
                missileMixerGroup
            );
        }

        Debug.Log(
            "Player " + shipMovement.playerNumber +
            " fired " + missilePrefab.name +
            " at " + currentTarget.name
        );
    }

    IEnumerator ReloadBigMissiles()
    {
        bigMissileReloading = true;
        bigReloadTimer = bigMissileReloadTime;

        yield return new WaitForSeconds(bigMissileReloadTime);

        bigMissilesRemaining = maxBigMissileAmmo;

        bigReloadTimer = 0f;
        bigMissileReloading = false;

        Debug.Log("BIG MISSILES FULLY RELOADED!");
    }

    IEnumerator ReloadSmallMissiles()
    {
        smallMissileReloading = true;
        smallReloadTimer = smallMissileReloadTime;

        yield return new WaitForSeconds(smallMissileReloadTime);

        smallMissilesRemaining = maxSmallMissileAmmo;

        smallReloadTimer = 0f;
        smallMissileReloading = false;

        Debug.Log("SMALL MISSILES FULLY RELOADED!");
    }
}
