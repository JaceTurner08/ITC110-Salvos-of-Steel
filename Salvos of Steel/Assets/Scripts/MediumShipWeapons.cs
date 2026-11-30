
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Audio;
using System.Collections;

public class MediumShipWeapons : MonoBehaviour
{
    [Header("Mine Settings")]
    public GameObject minePrefab;
    public Transform mineLaunchPoint;
    public int maxMines = 5;

    [Header("Torpedo Settings")]
    public GameObject torpedoPrefab;

    public Transform leftTorpedo1;
    public Transform leftTorpedo2;
    public Transform leftTorpedo3;

    public Transform rightTorpedo1;
    public Transform rightTorpedo2;
    public Transform rightTorpedo3;

    public float torpedoLaunchInterval = 0.2f;
    public float torpedoCooldown = 10f;

    [Header("Torpedo Audio")]
    public AudioClip torpedoLaunchSound;
    public AudioMixerGroup torpedoMixerGroup;

    private int minesRemaining;
    private bool firingTorpedoes = false;
    private bool torpedoOnCooldown = false;

    void Start()
    {
        minesRemaining = maxMines;
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            DeployMine();
        }

        if (Keyboard.current.vKey.wasPressedThisFrame &&
            !firingTorpedoes &&
            !torpedoOnCooldown)
        {
            StartCoroutine(FireBroadside());
        }
    }

    void DeployMine()
    {
        if (minesRemaining <= 0)
        {
            Debug.Log("NO MINES REMAINING!");
            return;
        }

        if (minePrefab == null || mineLaunchPoint == null)
        {
            Debug.LogError("Mine prefab or launch point is missing!");
            return;
        }

        Instantiate(
            minePrefab,
            mineLaunchPoint.position,
            mineLaunchPoint.rotation
        );

        minesRemaining--;

        Debug.Log("MINE DEPLOYED! Remaining: " + minesRemaining);
    }

    IEnumerator FireBroadside()
    {
        if (torpedoPrefab == null)
        {
            Debug.LogError("Torpedo prefab is missing!");
            yield break;
        }

        if (leftTorpedo1 == null ||
            leftTorpedo2 == null ||
            leftTorpedo3 == null ||
            rightTorpedo1 == null ||
            rightTorpedo2 == null ||
            rightTorpedo3 == null)
        {
            Debug.LogError("One or more torpedo launch points are missing!");
            yield break;
        }

        firingTorpedoes = true;

        yield return StartCoroutine(FireTorpedo(
            leftTorpedo1, -transform.right));

        yield return new WaitForSeconds(torpedoLaunchInterval);

        yield return StartCoroutine(FireTorpedo(
            rightTorpedo1, transform.right));

        yield return new WaitForSeconds(torpedoLaunchInterval);

        yield return StartCoroutine(FireTorpedo(
            leftTorpedo2, -transform.right));

        yield return new WaitForSeconds(torpedoLaunchInterval);

        yield return StartCoroutine(FireTorpedo(
            rightTorpedo2, transform.right));

        yield return new WaitForSeconds(torpedoLaunchInterval);

        yield return StartCoroutine(FireTorpedo(
            leftTorpedo3, -transform.right));

        yield return new WaitForSeconds(torpedoLaunchInterval);

        yield return StartCoroutine(FireTorpedo(
            rightTorpedo3, transform.right));

        firingTorpedoes = false;

        Debug.Log("TORPEDO BROADSIDE COMPLETE!");

        // Begin the 10-second cooldown after the volley finishes.
        torpedoOnCooldown = true;

        yield return new WaitForSeconds(torpedoCooldown);

        torpedoOnCooldown = false;

        Debug.Log("TORPEDO BROADSIDE READY!");
    }

    IEnumerator FireTorpedo(
        Transform launchPoint,
        Vector2 direction)
    {
        GameObject torpedo = Instantiate(
            torpedoPrefab,
            launchPoint.position,
            launchPoint.rotation
        );

        TorpedoProjectile projectile =
            torpedo.GetComponent<TorpedoProjectile>();

        if (projectile == null)
        {
            Debug.LogError("Torpedo prefab is missing TorpedoProjectile!");
            Destroy(torpedo);
            yield break;
        }

        projectile.Launch(direction, transform.root);

        if (GameAudioManager.Instance != null)
        {
            GameAudioManager.Instance.PlaySound(
                torpedoLaunchSound,
                torpedoMixerGroup
            );
        }

        yield return null;
    }

    void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 18;
        style.fontStyle = FontStyle.Bold;
        style.normal.textColor = Color.white;

        GUI.Label(
            new Rect(Screen.width - 230, 200, 230, 30),
            "Q - Mines: " + minesRemaining,
            style
        );

        string torpedoStatus = firingTorpedoes
            ? "FIRING"
            : torpedoOnCooldown
                ? "COOLDOWN"
                : "READY";

        GUI.Label(
            new Rect(Screen.width - 230, 230, 230, 30),
            "V - Torpedoes: " + torpedoStatus,
            style
        );
    }
}
