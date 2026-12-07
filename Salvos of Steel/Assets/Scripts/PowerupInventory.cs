using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PowerupInventory : MonoBehaviour
{
    [Header("Powerup Inventory")]
    public int emergencyFuelCount = 0;
    public int airstrikeCount = 0;

    [Header("Smoke Screen Inventory")]
    public int smokeScreenCount = 0;

    [Header("Interception Inventory")]
    public int interceptionCount = 0;

    [Header("Railgun Inventory")]
    public int railgunCount = 0;

    [Header("Emergency Fuel Audio")]
    public AudioClip emergencyFuelPickupSound;
    public AudioClip emergencyFuelActivationSound;

    [Header("Airstrike Audio")]
    public AudioClip airstrikePickupSound;
    public AudioClip airstrikeActivationSound;

    [Header("Smoke Screen Audio")]
    public AudioClip smokeScreenPickupSound;
    public AudioClip smokeScreenActivationSound;

    [Header("Interception Audio")]
    public AudioClip interceptionPickupSound;
    public AudioClip interceptionActivationSound;

    [Header("Railgun Audio")]
    public AudioClip railgunPickupSound;
    public AudioClip railgunActivationSound;

    [Header("Repair Audio")]
    public AudioClip repairPickupSound;
    public AudioClip repairActivationSound;

    [Header("HUD Settings")]
    public bool showPowerupHUD = false;

    private static PowerupInventory hudOwner;

    private AudioSource audioSource;

    private AudioSource repairLoopSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;

        // Separate AudioSource for looping repair audio.
        repairLoopSource = gameObject.AddComponent<AudioSource>();
        repairLoopSource.playOnAwake = false;
        repairLoopSource.spatialBlend = 0f;
        repairLoopSource.loop = true;
    }

    // CENTRAL AUDIO PLAYBACK
    public void PlayPowerupSound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    // EMERGENCY FUEL
    public void AddEmergencyFuel()
    {
        emergencyFuelCount++;
        PlayPowerupSound(emergencyFuelPickupSound);

        Debug.Log("Emergency Fuel collected! Total: " + emergencyFuelCount);
    }

    public bool UseEmergencyFuel()
    {
        if (emergencyFuelCount <= 0)
            return false;

        emergencyFuelCount--;
        PlayPowerupSound(emergencyFuelActivationSound);

        return true;
    }

    // AIRSTRIKE
    public void AddAirstrike()
    {
        airstrikeCount++;
        PlayPowerupSound(airstrikePickupSound);

        Debug.Log("Airstrike collected! Total: " + airstrikeCount);
    }

    public bool UseAirstrike()
    {
        if (airstrikeCount <= 0)
            return false;

        airstrikeCount--;
        return true;
    }

    public void PlayAirstrikeActivationSound()
    {
        PlayPowerupSound(airstrikeActivationSound);
    }

    // SMOKE SCREEN
    public void AddSmokeScreen()
    {
        smokeScreenCount++;
        PlayPowerupSound(smokeScreenPickupSound);

        Debug.Log("Smoke Screen: " + smokeScreenCount);
    }

    public bool UseSmokeScreen()
    {
        if (smokeScreenCount <= 0)
            return false;

        smokeScreenCount--;
        PlayPowerupSound(smokeScreenActivationSound);

        return true;
    }

    // INTERCEPTION
    public void AddInterception()
    {
        interceptionCount++;
        PlayPowerupSound(interceptionPickupSound);

        Debug.Log("INTERCEPTION ADDED! Inventory: " + gameObject.name +
        " | Count: " + interceptionCount +
        " | Inventory ID: " + GetInstanceID());
    }

    public bool UseInterception()
    {
        if (interceptionCount <= 0)
            return false;

        interceptionCount--;
        PlayPowerupSound(interceptionActivationSound);

        return true;
    }

    // RAILGUN
    public void AddRailgun()
    {
        railgunCount++;
        PlayPowerupSound(railgunPickupSound);

        Debug.Log("Railgun collected! Total: " + railgunCount);
    }

    public bool UseRailgun()
    {
        if (railgunCount <= 0)
            return false;

        railgunCount--;
        return true;
    }

    public void PlayRailgunActivationSound()
    {
        PlayPowerupSound(railgunActivationSound);
    }

    // REPAIR
    public void PlayRepairPickupSound()
    {
        PlayPowerupSound(repairPickupSound);
    }

    public void PlayRepairActivationSound()
    {
        PlayPowerupSound(repairActivationSound);
    }

    public void StartRepairLoop()
    {
        if (repairActivationSound == null || repairLoopSource == null)
            return;

        if (repairLoopSource.isPlaying)
            return;

        repairLoopSource.clip = repairActivationSound;
        repairLoopSource.loop = true;
        repairLoopSource.Play();
    }

    public void StopRepairLoop()
    {
        if (repairLoopSource != null)
        {
            repairLoopSource.Stop();
            repairLoopSource.clip = null;
        }
    }

    // HUD
    private void OnEnable()
    {
        if (showPowerupHUD && hudOwner == null)
        {
            hudOwner = this;
        }
    }

    private void OnDisable()
    {
        if (hudOwner == this)
        {
            hudOwner = null;
        }
    }

    private void OnGUI()
    {
        if (!showPowerupHUD || hudOwner != this)
            return;

        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 18;
        style.normal.textColor = Color.white;
        style.fontStyle = FontStyle.Bold;

        GUI.Label(new Rect(Screen.width - 230, 20, 220, 30), "POWERUPS", style);
        GUI.Label(new Rect(Screen.width - 230, 50, 220, 30), "1 - Emergency Fuel: " + emergencyFuelCount, style);
        GUI.Label(new Rect(Screen.width - 230, 80, 220, 30), "2 - Airstrike: " + airstrikeCount, style);
        GUI.Label(new Rect(Screen.width - 230, 110, 250, 30), "3 - Smoke Screen: " + smokeScreenCount, style);
        GUI.Label(new Rect(Screen.width - 230, 140, 250, 30), "4 - Interception: " + interceptionCount, style);
        GUI.Label(new Rect(Screen.width - 230, 170, 250, 30), "5 - Railgun: " + railgunCount, style);
    }
}
