
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class HelicopterDeployment : MonoBehaviour
{
    [Header("Helicopter Settings")]
    public GameObject helicopterPrefab;
    public Transform helicopterSpawnPoint;

    [Header("Deployment")]
    public bool allowHelicopterDeployment = true;
    public float deploymentDelay = 15f;

    private GameObject activeHelicopter;
    private bool helicopterSpawnReady = false;

    private HeavyShipMovement shipMovement;

    private void Awake()
    {
        shipMovement = GetComponent<HeavyShipMovement>();
    }

    private void Start()
    {
        StartCoroutine(EnableHelicopterAfterDelay());
    }

    private IEnumerator EnableHelicopterAfterDelay()
    {
        yield return new WaitForSeconds(deploymentDelay);
        helicopterSpawnReady = true;

        Debug.Log("Helicopter deployment is ready for Player " +
                  (shipMovement != null ? shipMovement.playerNumber : 0));
    }

    private void Update()
    {
        if (!allowHelicopterDeployment || shipMovement == null)
            return;

        bool deployPressed = false;

        // Player 1: Keyboard H
        if (shipMovement.playerNumber == 1)
        {
            if (Keyboard.current != null &&
                Keyboard.current.hKey.wasPressedThisFrame)
            {
                deployPressed = true;
            }
        }

        // Player 2: Left stick click (L3)
        else if (shipMovement.playerNumber == 2)
        {
            if (Gamepad.current != null &&
                Gamepad.current.leftStickButton.wasPressedThisFrame)
            {
                deployPressed = true;
            }
        }

        if (deployPressed)
        {
            if (!helicopterSpawnReady)
            {
                Debug.Log("Helicopter deployment unavailable. Wait 15 seconds.");
                return;
            }

            DeployHelicopter();
        }
    }

    private void DeployHelicopter()
    {
        if (activeHelicopter != null)
        {
            Debug.Log("Helicopter is already deployed.");
            return;
        }

        if (helicopterPrefab == null || helicopterSpawnPoint == null)
        {
            Debug.LogWarning("Assign the helicopter prefab and spawn point!");
            return;
        }

        activeHelicopter = Instantiate(
            helicopterPrefab,
            helicopterSpawnPoint.position,
            helicopterSpawnPoint.rotation
        );

        HelicopterController controller =
            activeHelicopter.GetComponent<HelicopterController>();

        if (controller != null)
        {
            controller.Initialize(transform);
            Debug.Log("Player " + shipMovement.playerNumber +
                      " deployed their helicopter!");
        }
        else
        {
            Debug.LogError("Helicopter prefab is missing HelicopterController!");

            Destroy(activeHelicopter);
            activeHelicopter = null;
        }
    }
}
