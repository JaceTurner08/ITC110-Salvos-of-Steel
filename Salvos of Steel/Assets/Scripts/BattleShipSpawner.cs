using UnityEngine;

public class BattleShipSpawner : MonoBehaviour
{
    [Header("Ship Prefabs")]
    public GameObject lightShipPrefab;
    public GameObject mediumShipPrefab;
    public GameObject heavyShipPrefab;

    [Header("Player Spawn Points")]
    public Transform player1SpawnPoint;
    public Transform player2SpawnPoint;

    [Header("Player 2 Cursor")]
    public Player2CursorController player2Cursor;

    [Header("Player HUDs")]
    public PlayerHUDController player1HUD;
    public PlayerHUDController player2HUD;

    private void Start()
    {
        SpawnPlayers();
    }

    void SpawnPlayers()
    {
        // Spawn Player 1
        GameObject player1Ship = GetShipPrefab(MatchSetup.Player1Ship);
        GameObject spawnedPlayer1 = null;

        if (player1Ship != null && player1SpawnPoint != null)
        {
            spawnedPlayer1 = Instantiate(
                player1Ship,
                player1SpawnPoint.position,
                player1SpawnPoint.rotation
            );

            HeavyShipMovement movement1 =
                spawnedPlayer1.GetComponent<HeavyShipMovement>();

            if (movement1 != null)
                movement1.playerNumber = 1;

            Debug.Log("Player 1 spawned as: " + MatchSetup.Player1Ship);
        }
        else
        {
            Debug.LogError("Player 1 ship prefab or spawn point is missing!");
        }

        // Spawn Player 2
        GameObject player2Ship = GetShipPrefab(MatchSetup.Player2Ship);
        GameObject spawnedPlayer2 = null;

        if (player2Ship != null && player2SpawnPoint != null)
        {
            spawnedPlayer2 = Instantiate(
                player2Ship,
                player2SpawnPoint.position,
                player2SpawnPoint.rotation
            );

            HeavyShipMovement movement2 =
                spawnedPlayer2.GetComponent<HeavyShipMovement>();

            if (movement2 != null)
            {
                movement2.playerNumber = 2;

                Debug.Log("Player 2 assigned player number: " +
                    movement2.playerNumber);
            }

            Debug.Log("Player 2 spawned as: " + MatchSetup.Player2Ship);
        }
        else
        {
            Debug.LogError("Player 2 ship prefab or spawn point is missing!");
        }

        // Connect Player 1 HUD
        if (player1HUD != null && spawnedPlayer1 != null)
        {
            player1HUD.Initialize(spawnedPlayer1);
        }
        else
        {
            Debug.LogError("Player 1 HUD or spawned ship is missing!");
        }

        // Connect Player 2 HUD
        if (player2HUD != null && spawnedPlayer2 != null)
        {
            player2HUD.Initialize(spawnedPlayer2);
        }
        else
        {
            Debug.LogError("Player 2 HUD or spawned ship is missing!");
        }

        // Connect Player 2's cursor to Player 1's ship
        if (player2Cursor != null && spawnedPlayer1 != null)
        {
            player2Cursor.SetPlayer1Target(spawnedPlayer1.transform);
            Debug.Log("Player 2 cursor connected to Player 1.");
        }
        else
        {
            Debug.LogWarning(
                "Player 2 cursor or Player 1 ship reference is missing!"
            );
        }
    }

    GameObject GetShipPrefab(ShipType shipType)
    {
        switch (shipType)
        {
            case ShipType.Light:
                return lightShipPrefab;

            case ShipType.Medium:
                return mediumShipPrefab;

            case ShipType.Heavy:
                return heavyShipPrefab;

            default:
                return null;
        }
    }
}
