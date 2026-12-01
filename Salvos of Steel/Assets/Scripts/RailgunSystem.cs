using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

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

    [Header("Beam Settings")]
    [Tooltip("Extra width for detecting enemies hit by the beam.")]
    public float damageWidthMultiplier = 1f;

    private PowerupInventory inventory;
    private Camera mainCamera;

    private bool isAiming = false;
    private bool isCharging = false;

    private float chargeTimer = 0f;
    private Vector2 selectedPoint;

    void Awake()
    {
        inventory = GetComponent<PowerupInventory>();
    }

    void Start()
    {
        mainCamera = Camera.main;
    }

    void Update()
    {
        if (Keyboard.current == null || Mouse.current == null)
            return;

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
                Debug.Log("RAILGUN READY! CLICK YOUR TARGET LOCATION!");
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
                SelectFiringPoint();
            }
        }
    }

    void SelectFiringPoint()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        if (mainCamera == null || railgunLaunchPoint == null)
        {
            Debug.LogError("Railgun camera or launch point is missing!");
            return;
        }

        if (railgunBeamPrefab == null)
        {
            Debug.LogError("Railgun beam prefab is missing!");
            return;
        }

        Vector3 mousePosition =
            Mouse.current.position.ReadValue();

        Vector3 worldPosition =
            mainCamera.ScreenToWorldPoint(mousePosition);

        selectedPoint = new Vector2(
            worldPosition.x,
            worldPosition.y
        );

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

        Debug.Log("RAILGUN CHARGING! " + chargeTime + " SECONDS!");
    }

    void FireRailgun()
    {
        if (railgunLaunchPoint == null || railgunBeamPrefab == null)
        {
            Debug.LogError("Railgun launch point or beam prefab is missing!");
            return;
        }

        Vector2 shipPosition = railgunLaunchPoint.position;

        Vector2 direction = selectedPoint - shipPosition;

        float distance = direction.magnitude;

        if (distance <= 0.01f)
            return;

        direction.Normalize();

        // The clicked location is the center of the beam.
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
            Debug.LogError("Railgun prefab needs a SpriteRenderer!", beam);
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
            Debug.LogError("Railgun beam has an invalid sprite length!");
            Destroy(beam);
            return;
        }

        // Scale only along the beam's length.
        originalScale.x *= desiredBeamLength / originalLength;

        beam.transform.localScale = originalScale;

        // Detect every enemy intersecting the beam.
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
