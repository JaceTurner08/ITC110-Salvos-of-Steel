
using UnityEngine;
using UnityEngine.Audio;

[RequireComponent(typeof(Rigidbody2D))]
public class TorpedoProjectile : MonoBehaviour
{
    [Header("Torpedo Settings")]
    public float speed = 8f;
    public float damage = 4000f;
    public float lifetime = 15f;

    [Header("Obstacle Detection")]
    public LayerMask obstacleLayers;

    [Header("Torpedo Audio")]
    public AudioClip travelSound;
    public AudioClip impactSound;
    public AudioMixerGroup torpedoMixerGroup;
    [Range(0f, 1f)]
    public float travelVolume = 0.25f;
    [Range(0f, 1f)]
    public float impactVolume = 0.8f;

    private Rigidbody2D rb;
    private Vector2 direction;
    private Transform ownerRoot;
    private bool hasHit = false;

    private AudioSource travelAudioSource;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Launch(Vector2 launchDirection, Transform launchingShip)
    {
        direction = launchDirection.normalized;
        ownerRoot = launchingShip;

        // Point the triangle in its direction of travel.
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        rb.linearVelocity = direction * speed;

        StartTravelSound();

        Destroy(gameObject, lifetime);
    }

    private void StartTravelSound()
    {
        if (travelSound == null)
            return;

        travelAudioSource = gameObject.AddComponent<AudioSource>();

        travelAudioSource.clip = travelSound;
        travelAudioSource.loop = true;
        travelAudioSource.volume = travelVolume;
        travelAudioSource.spatialBlend = 0f;
        travelAudioSource.playOnAwake = false;
        travelAudioSource.outputAudioMixerGroup = torpedoMixerGroup;

        travelAudioSource.Play();
    }

    private void PlayImpactSound()
    {
        if (impactSound == null)
            return;

        GameObject soundObject = new GameObject("TorpedoImpactSound");

        AudioSource source = soundObject.AddComponent<AudioSource>();

        source.clip = impactSound;
        source.volume = impactVolume;
        source.spatialBlend = 0f;
        source.outputAudioMixerGroup = torpedoMixerGroup;

        source.Play();

        Destroy(soundObject, impactSound.length);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit)
            return;

        // Ignore the ship that launched this torpedo.
        if (ownerRoot != null && other.transform.root == ownerRoot)
            return;

        // Destroy the torpedo when it touches an obstacle.
        if ((obstacleLayers.value & (1 << other.gameObject.layer)) != 0)
        {
            hasHit = true;
            PlayImpactSound();
            Destroy(gameObject);
            return;
        }

        // Damage enemy ships and destroy the torpedo.
        EnemyHealth enemy = other.GetComponentInParent<EnemyHealth>();

        if (enemy != null)
        {
            hasHit = true;
            enemy.TakeDamage(damage);
            PlayImpactSound();
            Destroy(gameObject);
        }
    }
}
