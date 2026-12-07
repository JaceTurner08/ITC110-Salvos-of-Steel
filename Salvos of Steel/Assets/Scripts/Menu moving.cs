using UnityEngine;

public class Menumoving : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float directionChangeTime = 5f;

    private float timer = 0f;
    private bool movingRight = true;

    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        UpdateSpriteDirection();
    }

    void Update()
    {
        // Move in the current direction.
        float direction = movingRight ? 1f : -1f;

        transform.position += Vector3.right *
                              direction *
                              moveSpeed *
                              Time.deltaTime;

        // Count down the direction timer.
        timer += Time.deltaTime;

        // Reverse direction every 5 seconds.
        if (timer >= directionChangeTime)
        {
            timer = 0f;
            movingRight = !movingRight;

            UpdateSpriteDirection();
        }
    }

    void UpdateSpriteDirection()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = !movingRight;
        }
    }
}
