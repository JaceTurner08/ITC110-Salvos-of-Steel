using UnityEngine;

public class InterceptionPickup : MonoBehaviour
{

    private bool collected = false;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected)
            return;

        PowerupInventory inventory =
            other.GetComponentInParent<PowerupInventory>();

        if (inventory == null)
            return;

        collected = true;

        Debug.Log("Pickup collected! Pickup ID: " + GetInstanceID());

        inventory.AddInterception();

        Destroy(gameObject);
    }
}
