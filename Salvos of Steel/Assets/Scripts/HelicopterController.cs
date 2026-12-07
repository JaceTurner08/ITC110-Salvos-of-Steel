using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(AudioSource))]
public class HelicopterController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float rotationSpeed = 180f;

    [Header("Targeting")]
    public float targetSearchInterval = 0.5f;

    [Header("Weapons")]
    public GameObject missilePrefab;
    public Transform missileLaunchPoint;
    public int maxMissiles = 10;
    public float missileFireRate = 1.5f;

    [Header("Combat Distance")]
    public float desiredDistance = 5f;
    public float distanceTolerance = 0.5f;

    [Header("Helicopter Audio")]
    public AudioClip helicopterEngineSound;
    public AudioClip helicopterMissileSound;
    [Range(0f, 1f)]
    public float engineVolume = 0.5f;
    [Range(0f, 1f)]
    public float missileVolume = 1f;

    private int missilesRemaining;
    private float fireTimer;
    private float searchTimer;

    private Rigidbody2D rb;
    private Transform owner;
    private Transform currentTarget;

    private AudioSource engineAudioSource;
    private AudioSource missileAudioSource;

    public Transform Owner => owner;

    private bool returning;

    public void Initialize(Transform playerShip)
    {
        owner = playerShip;
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        missilesRemaining = maxMissiles;

        // Engine audio source.
        engineAudioSource = GetComponent<AudioSource>();
        engineAudioSource.playOnAwake = false;
        engineAudioSource.loop = true;
        engineAudioSource.spatialBlend = 0f;
        engineAudioSource.volume = engineVolume;

        // Separate missile audio source.
        missileAudioSource = gameObject.AddComponent<AudioSource>();
        missileAudioSource.playOnAwake = false;
        missileAudioSource.loop = false;
        missileAudioSource.spatialBlend = 0f;
        missileAudioSource.volume = missileVolume;

        // Start helicopter engine sound.
        if (helicopterEngineSound != null)
        {
            engineAudioSource.clip = helicopterEngineSound;
            engineAudioSource.Play();
        }
    }

    void Update()
    {
        if (returning)
            return;

        searchTimer -= Time.deltaTime;

        if (searchTimer <= 0f || currentTarget == null)
        {
            FindNearestTarget();
            searchTimer = targetSearchInterval;
        }

        if (currentTarget == null || missilesRemaining <= 0)
            return;

        float distance = Vector2.Distance(
            transform.position,
            currentTarget.position
        );

        bool inFiringRange =
            Mathf.Abs(distance - desiredDistance) <= distanceTolerance;

        if (inFiringRange)
        {
            fireTimer -= Time.deltaTime;

            if (fireTimer <= 0f)
            {
                FireMissile();
                fireTimer = missileFireRate;
            }
        }
    }

    void FixedUpdate()
    {
        if (returning)
        {
            ReturnToOwner();
            return;
        }

        if (currentTarget != null)
        {
            MaintainDistance(currentTarget.position);
        }
    }

    void MaintainDistance(Vector2 destination)
    {
        Vector2 direction = destination - rb.position;
        float distance = direction.magnitude;

        if (distance < 0.01f)
            return;

        direction.Normalize();

        float targetAngle =
            Mathf.Atan2(direction.y, direction.x) *
            Mathf.Rad2Deg - 90f;

        float newAngle = Mathf.MoveTowardsAngle(
            rb.rotation,
            targetAngle,
            rotationSpeed * Time.fixedDeltaTime
        );

        rb.MoveRotation(newAngle);

        Vector2 desiredPosition =
            destination - direction * desiredDistance;

        if (Mathf.Abs(distance - desiredDistance) > distanceTolerance)
        {
            rb.MovePosition(Vector2.MoveTowards(
                rb.position,
                desiredPosition,
                moveSpeed * Time.fixedDeltaTime
            ));
        }
    }

    void FindNearestTarget()
    {
        currentTarget = null;
        float nearestDistance = Mathf.Infinity;

        EnemyHealth[] enemies =
            FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None);

        foreach (EnemyHealth enemy in enemies)
        {
            if (enemy == null)
                continue;

            CheckTarget(enemy.transform, ref nearestDistance);
        }

        PlayerHealth[] players =
            FindObjectsByType<PlayerHealth>(FindObjectsSortMode.None);

        foreach (PlayerHealth player in players)
        {
            if (player == null)
                continue;

            if (owner != null &&
                player.transform.root == owner.root)
                continue;

            CheckTarget(player.transform, ref nearestDistance);
        }
    }

    void CheckTarget(Transform candidate, ref float nearestDistance)
    {
        float distance = Vector2.Distance(
            transform.position,
            candidate.position
        );

        if (distance < nearestDistance)
        {
            nearestDistance = distance;
            currentTarget = candidate;
        }
    }

    void FireMissile()
    {
        if (missilePrefab == null || missileLaunchPoint == null)
        {
            Debug.LogWarning(
                "Helicopter missile prefab or launch point is missing!"
            );
            return;
        }

        if (currentTarget == null)
            return;

        GameObject missile = Instantiate(
            missilePrefab,
            missileLaunchPoint.position,
            missileLaunchPoint.rotation
        );

        HelicopterMissile projectile =
            missile.GetComponent<HelicopterMissile>();

        if (projectile == null)
        {
            Debug.LogError(
                "Helicopter missile prefab is missing HelicopterMissile!"
            );

            Destroy(missile);
            return;
        }

        projectile.SetTarget(currentTarget);

        // Play helicopter missile launch sound.
        if (helicopterMissileSound != null)
        {
            missileAudioSource.PlayOneShot(
                helicopterMissileSound,
                missileVolume
            );
        }

        missilesRemaining--;

        Debug.Log(
            "Helicopter missiles remaining: " + missilesRemaining
        );

        if (missilesRemaining <= 0)
        {
            BeginReturn();
        }
    }

    void MoveToward(Vector2 destination)
    {
        Vector2 direction = destination - rb.position;

        if (direction.sqrMagnitude < 0.01f)
            return;

        direction.Normalize();

        rb.MovePosition(Vector2.MoveTowards(
            rb.position,
            destination,
            moveSpeed * Time.fixedDeltaTime
        ));

        float targetAngle =
            Mathf.Atan2(direction.y, direction.x) *
            Mathf.Rad2Deg - 90f;

        float newAngle = Mathf.MoveTowardsAngle(
            rb.rotation,
            targetAngle,
            rotationSpeed * Time.fixedDeltaTime
        );

        rb.MoveRotation(newAngle);
    }

    public void BeginReturn()
    {
        returning = true;
        currentTarget = null;
    }

    void ReturnToOwner()
    {
        if (owner == null)
        {
            Destroy(gameObject);
            return;
        }

        float distance = Vector2.Distance(
            rb.position,
            owner.position
        );

        if (distance < 0.5f)
        {
            Destroy(gameObject);
            return;
        }

        MoveToward(owner.position);
    }
}
