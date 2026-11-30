using UnityEngine;

public class RailgunPickup : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        PowerupInventory inventory =
            other.GetComponentInParent<PowerupInventory>();

        if (inventory == null)
            return;

        inventory.AddRailgun();

        Debug.Log("RAILGUN COLLECTED!");

        Destroy(gameObject);
    }
}
