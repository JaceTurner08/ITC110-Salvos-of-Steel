using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PowerupInventory))]
public class RailgunSystem : MonoBehaviour
{
    [Header("Railgun Settings")]
    public GameObject railgunBeamPrefab;
    public Transform railgunLaunchPoint;

    public float chargeTime = 4f;
    public float damage = 25000f;
    public float beamLifetime = 2f;

    public AudioClip railgunFire;
    public AudioMixerGroup railgunMixerGroup;

    [Header("Beam Settings")]
    [Tooltip("Extra width for detecting enemies hit by the beam.")]
    public float damageWidthMultiplier = 1f;

    private PowerupInventory inventory;
    private HeavyShipMovement shipMovement;
    private Player2CursorController player2Cursor;

    private Camera mainCamera;

    private bool isAiming = false;
    private bool isCharging = false;

    private float chargeTimer = 0f;
    private Vector2 selectedPoint;

    void Awake()
    {
        inventory = GetComponent<PowerupInventory>();
        shipMovement = GetComponent<HeavyShipMovement>();
    }

    void Start()
    {
        mainCamera = Camera.main;

        if (shipMovement != null && shipMovement.playerNumber == 2)
        {
            player2Cursor =
                FindAnyObjectByType<Player2CursorController>();
        }
    }

    void Update()
    {
        if (shipMovement == null)
            return;

        // CHARGING — BOTH PLAYERS
        if (isCharging)
        {
            chargeTimer -= Time.deltaTime;

            if (chargeTimer <= 0f)
            {
                chargeTimer = 0f;
                FireRailgun();
                isCharging = false;
            }

            return;
        }

        // PLAYER 1 — KEYBOARD AND MOUSE
        if (shipMovement.playerNumber == 1)
        {
            if (Keyboard.current == null || Mouse.current == null)
                return;

            if (Keyboard.current.digit5Key.wasPressedThisFrame ||
                Keyboard.current.numpad5Key.wasPressedThisFrame)
            {
                if (isAiming)
                {
                    isAiming = false;
                    Debug.Log("RAILGUN AIMING CANCELLED!");
                }
                else if (inventory.railgunCount > 0)
                {
                    isAiming = true;
                    Debug.Log(
                        "RAILGUN READY! CLICK YOUR TARGET LOCATION!"
                    );
                }
                else
                {
                    Debug.Log("NO RAILGUN AVAILABLE!");
                }
            }

            if (isAiming)
            {
                if (Keyboard.current.escapeKey.wasPressedThisFrame)
                {
                    isAiming = false;
                    Debug.Log("RAILGUN AIMING CANCELLED!");
                    return;
                }

                if (Mouse.current.leftButton.wasPressedThisFrame)
                {
                    SelectFiringPoint(
                        GetMouseWorldPosition()
                    );
                }
            }
        }

        // PLAYER 2 — CONTROLLER
        if (shipMovement.playerNumber == 2 &&
            Gamepad.current != null)
        {
            if (Gamepad.current.dpad.left.wasPressedThisFrame)
            {
                if (player2Cursor == null)
                {
                    Debug.LogError(
                        "Player 2 Cursor Controller was not found!"
                    );
                    return;
                }

                if (inventory.railgunCount <= 0)
                {
                    Debug.Log("NO RAILGUN AVAILABLE!");
                    return;
                }

                SelectFiringPoint(
                    player2Cursor.transform.position
                );
            }
        }
    }

    Vector2 GetMouseWorldPosition()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        if (mainCamera == null || Mouse.current == null)
            return Vector2.zero;

        Vector3 mousePosition =
            Mouse.current.position.ReadValue();

        Vector3 worldPosition =
            mainCamera.ScreenToWorldPoint(mousePosition);

        return new Vector2(
            worldPosition.x,
            worldPosition.y
        );
    }

    void SelectFiringPoint(Vector2 firingPosition)
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        if (railgunLaunchPoint == null)
        {
            Debug.LogError("Railgun launch point is missing!");
            return;
        }

        if (railgunBeamPrefab == null)
        {
            Debug.LogError("Railgun beam prefab is missing!");
            return;
        }

        selectedPoint = firingPosition;

        Vector2 direction =
            selectedPoint - (Vector2)railgunLaunchPoint.position;

        if (direction.sqrMagnitude < 0.01f)
        {
            Debug.Log("SELECT A POINT FURTHER AWAY FROM YOUR SHIP!");
            return;
        }

        if (!inventory.UseRailgun())
        {
            isAiming = false;
            Debug.Log("NO RAILGUN AVAILABLE!");
            return;
        }

        isAiming = false;
        isCharging = true;
        chargeTimer = chargeTime;

        // Play charging sound immediately.
        if (GameAudioManager.Instance != null &&
            railgunFire != null)
        {
            GameAudioManager.Instance.PlaySound(
                railgunFire,
                railgunMixerGroup
            );
        }

        Debug.Log(
            "RAILGUN CHARGING! " + chargeTime + " SECONDS!"
        );
    }

    void FireRailgun()
    {
        if (railgunLaunchPoint == null ||
            railgunBeamPrefab == null)
        {
            Debug.LogError(
                "Railgun launch point or beam prefab is missing!"
            );
            return;
        }

        Vector2 shipPosition = railgunLaunchPoint.position;

        Vector2 direction = selectedPoint - shipPosition;

        float distance = direction.magnitude;

        if (distance <= 0.01f)
            return;

        direction.Normalize();

        float desiredBeamLength = distance * 2f;

        float angle =
            Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        GameObject beam = Instantiate(
            railgunBeamPrefab,
            selectedPoint,
            Quaternion.Euler(0f, 0f, angle)
        );

        Vector3 originalScale = beam.transform.localScale;

        SpriteRenderer spriteRenderer =
            beam.GetComponent<SpriteRenderer>();

        if (spriteRenderer == null)
        {
            Debug.LogError(
                "Railgun prefab needs a SpriteRenderer!",
                beam
            );

            Destroy(beam);
            return;
        }

        float originalLength =
            spriteRenderer.sprite.bounds.size.x *
            Mathf.Abs(originalScale.x);

        float beamWidth =
            spriteRenderer.sprite.bounds.size.y *
            Mathf.Abs(originalScale.y);

        if (originalLength <= 0f)
        {
            Debug.LogError(
                "Railgun beam has an invalid sprite length!"
            );

            Destroy(beam);
            return;
        }

        originalScale.x *=
            desiredBeamLength / originalLength;

        beam.transform.localScale = originalScale;

        DamageEnemiesAlongBeam(
            selectedPoint,
            desiredBeamLength,
            beamWidth * damageWidthMultiplier,
            angle
        );

        Destroy(beam, beamLifetime);

        Debug.Log("RAILGUN FIRED! " + damage + " DAMAGE!");
    }

    void DamageEnemiesAlongBeam(
        Vector2 center,
        float beamLength,
        float beamWidth,
        float angle)
    {
        Collider2D[] hits = Physics2D.OverlapBoxAll(
            center,
            new Vector2(beamLength, beamWidth),
            angle
        );

        HashSet<EnemyHealth> damagedEnemies =
            new HashSet<EnemyHealth>();

        foreach (Collider2D hit in hits)
        {
            EnemyHealth enemy =
                hit.GetComponentInParent<EnemyHealth>();

            if (enemy == null)
                continue;

            if (damagedEnemies.Contains(enemy))
                continue;

            damagedEnemies.Add(enemy);

            enemy.TakeDamage(damage);

            Debug.Log(
                "RAILGUN HIT: " + enemy.gameObject.name +
                " FOR " + damage + " DAMAGE!"
            );
        }
    }

    void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);

        style.fontSize = 18;
        style.fontStyle = FontStyle.Bold;
        style.normal.textColor = Color.white;

        string message = "";

        if (isAiming)
        {
            message = "RAILGUN: SELECT FIRING POINT [LEFT CLICK]";
        }
        else if (isCharging)
        {
            message = "RAILGUN CHARGING: " +
                      chargeTimer.ToString("F1") + "s";
        }

        if (!string.IsNullOrEmpty(message))
        {
            GUI.Label(
                new Rect(20f, 320f, 550f, 30f),
                message,
                style
            );
        }
    }
}
