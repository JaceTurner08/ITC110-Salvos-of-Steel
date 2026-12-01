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

        // Check all colliders for an opposing player ship.
        Collider2D[] playerHits = Physics2D.OverlapPointAll(targetPosition);

        foreach (Collider2D hit in playerHits)
        {
            PlayerHealth player =
                hit.GetComponentInParent<PlayerHealth>();

            if (player != null && player.transform != transform)
            {
                newTarget = player.transform;
                break;
            }
        }

        // If no player ship is under the mouse, check enemies.
        if (newTarget == null)
        {
            Collider2D hit = Physics2D.OverlapPoint(
                targetPosition,
                enemyLayer
            );

            if (hit != null)
            {
                EnemyHealth enemy =
                    hit.GetComponentInParent<EnemyHealth>();

                HelicopterHealth helicopter =
                    hit.GetComponentInParent<HelicopterHealth>();

                if (enemy != null)
                    newTarget = enemy.transform;
                else if (helicopter != null)
                    newTarget = helicopter.transform;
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

        if (player2Cursor == null ||
            !player2Cursor.IsLockedOn ||
            player2Cursor.player1Target == null)
        {
            ResetTargeting();
            return;
        }

        PlayerHealth player =
            player2Cursor.player1Target.GetComponentInParent<PlayerHealth>();

        if (player == null)
        {
            ResetTargeting();
            return;
        }

        ProcessTarget(player.transform, true);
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
            currentTarget = newTarget;
            currentLockTime = 0f;
            targetLocked = false;

            if (targetLockSound != null && lockOnAudioSource != null)
            {
                lockOnAudioSource.PlayOneShot(targetLockSound);
            }
        }

        // Player 2's L2 lock is immediate.
        if (instantLock)
        {
            targetLocked = true;
            currentLockTime = lockOnTime;
        }
        // Player 1 retains the five-second lock.
        else if (!targetLocked)
        {
            currentLockTime += Time.deltaTime;

            if (currentLockTime >= lockOnTime)
            {
                targetLocked = true;
                Debug.Log("TARGET LOCKED: " + currentTarget.name);
            }
        }
    }

    void ResetTargeting()
    {
        currentTarget = null;
        currentLockTime = 0f;
        targetLocked = false;
    }

    void FireBigMissile()
    {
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
            true,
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

    void OnGUI()
    {
        GUIStyle titleStyle = new GUIStyle(GUI.skin.label);
        titleStyle.fontSize = 17;
        titleStyle.fontStyle = FontStyle.Bold;
        titleStyle.normal.textColor = Color.white;

        GUIStyle normalStyle = new GUIStyle(GUI.skin.label);
        normalStyle.fontSize = 14;
        normalStyle.normal.textColor = Color.white;

        float x = uiPosition.x;
        float y = uiPosition.y;

        GUI.Label(
            new Rect(x, y, 250, 25),
            "MISSILE SYSTEM",
            titleStyle
        );

        y += 25;

        GUI.Label(
            new Rect(x, y, 250, 22),
            "BIG MISSILES: " +
            bigMissilesRemaining + "/" +
            maxBigMissileAmmo,
            normalStyle
        );

        y += 22;

        if (bigMissileReloading)
        {
            GUI.Label(
                new Rect(x, y, 250, 22),
                "Big Reload: " +
                Mathf.Max(0f, bigReloadTimer).ToString("F1") + "s",
                normalStyle
            );

            y += 22;
        }

        GUI.Label(
            new Rect(x, y, 250, 22),
            "SMALL MISSILES: " +
            smallMissilesRemaining + "/" +
            maxSmallMissileAmmo,
            normalStyle
        );

        y += 22;

        if (smallMissileReloading)
        {
            GUI.Label(
                new Rect(x, y, 250, 22),
                "Small Reload: " +
                Mathf.Max(0f, smallReloadTimer).ToString("F1") + "s",
                normalStyle
            );

            y += 22;
        }

        y += 8;

        if (currentTarget != null)
        {
            if (targetLocked)
            {
                GUI.Label(
                    new Rect(x, y, 300, 25),
                    "TARGET LOCKED: " + currentTarget.name,
                    titleStyle
                );
            }
            else
            {
                GUI.Label(
                    new Rect(x, y, 300, 25),
                    "LOCKING: " +
                    currentLockTime.ToString("F1") +
                    " / " + lockOnTime + "s",
                    normalStyle
                );
            }
        }
        else
        {
            GUI.Label(
                new Rect(x, y, 300, 25),
                "NO TARGET",
                normalStyle
            );
        }
    }
}
