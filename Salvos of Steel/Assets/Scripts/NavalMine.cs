using UnityEngine;
using System.Collections;

public class NavalMine : MonoBehaviour
{
    [Header("Mine Settings")]
    public int damage = 10000;
    public float armingDelay = 1f;
    public float fadeDelay = 5f;
    public float fadeDuration = 1f;

    private SpriteRenderer spriteRenderer;
    private Collider2D mineCollider;
    private bool isArmed = false;
    private bool hasExploded = false;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        mineCollider = GetComponent<Collider2D>();
    }

    void Start()
    {
        StartCoroutine(ArmMine());
        StartCoroutine(FadeMine());
    }

    IEnumerator ArmMine()
    {
        yield return new WaitForSeconds(armingDelay);
        isArmed = true;
        Debug.Log("NAVAL MINE ARMED!");
    }

    IEnumerator FadeMine()
    {
        yield return new WaitForSeconds(fadeDelay);

        if (spriteRenderer == null)
            yield break;

        Color originalColor = spriteRenderer.color;
        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;

            float alpha = Mathf.Lerp(1f, 0f, timer / fadeDuration);
            spriteRenderer.color = new Color(
                originalColor.r,
                originalColor.g,
                originalColor.b,
                alpha
            );

            yield return null;
        }

        spriteRenderer.enabled = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isArmed || hasExploded)
            return;

        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();
        EnemyHealth enemy = other.GetComponentInParent<EnemyHealth>();

        if (player == null && enemy == null)
            return;

        hasExploded = true;

        if (player != null)
            player.TakeDamage(damage);

        if (enemy != null)
            enemy.TakeDamage(damage);

        Debug.Log("NAVAL MINE DETONATED! Damage: " + damage);

        Destroy(gameObject);
    }
}
