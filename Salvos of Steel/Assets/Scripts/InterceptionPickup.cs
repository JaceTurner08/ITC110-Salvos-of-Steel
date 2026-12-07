using UnityEngine;

public class InterceptionPickup : MonoBehaviour
{
    private bool collected = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log(
            "INTERCEPTION TRIGGER | Pickup ID: " +
            GetInstanceID() +
            " | Collider: " + other.name +
            " | Collider ID: " + other.GetInstanceID()
        );

        if (collected)
        {
            Debug.Log("DUPLICATE BLOCKED | Pickup ID: " + GetInstanceID());
            return;
        }

        PowerupInventory inventory =
            other.GetComponentInParent<PowerupInventory>();

        if (inventory == null)
            return;

        collected = true;

        Debug.Log(
            "AWARDING INTERCEPTION | Pickup ID: " +
            GetInstanceID() +
            " | Inventory ID: " + inventory.GetInstanceID()
        );

        inventory.AddInterception();

        Destroy(gameObject);
    }
}