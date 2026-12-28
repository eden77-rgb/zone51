using UnityEngine;
using UnityEngine.SceneManagement;

public class DarknessManager : MonoBehaviour
{
    [Header("Light & Survival time")]
    public Light flashlight;
    public float maxTimeInDark = 8f;

    [Header("Streetlight safe areas")]
    [Tooltip("Distance from an active streetlight at which darkness stops building.")]
    public float streetlightSafeRadius = 14f;

    [Header("Shadow")]
    public GameObject shadowPrefab;
    public Transform spawnPoint;

    [Header("Fear")]
    [Tooltip("Optional camera. The player camera is found automatically when empty.")]
    public Camera fearCamera;
    [Range(0f, 1f)] public float fearSmoothing = 4f;
    public float maximumFovPulse = 5f;
    public float maximumCameraShake = 0.045f;
    public float deathTransitionDelay = 1.5f;

    private float darkTimer;
    private float fear;
    private float streetlightGraceTimer;
    private bool isGameOverTriggered;
    private bool hasSpawnedShadow;
    private Vector3 cameraStartPosition;
    private float cameraStartFov;
    private Light[] sceneLights;

    private void Start()
    {
        if (flashlight == null) Debug.LogError("DarknessManager: assign the flashlight.", this);
        if (shadowPrefab == null) Debug.LogError("DarknessManager: assign the shadow prefab.", this);
        if (spawnPoint == null) Debug.LogError("DarknessManager: assign the shadow spawn point.", this);

        if (fearCamera == null) fearCamera = GetComponentInChildren<Camera>();
        if (fearCamera != null)
        {
            cameraStartPosition = fearCamera.transform.localPosition;
            cameraStartFov = fearCamera.fieldOfView;
        }

        sceneLights = FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None);
    }

    private void Update()
    {
        if (isGameOverTriggered) return;

        bool flashlightIsOn = flashlight != null && flashlight.enabled && flashlight.gameObject.activeInHierarchy;
        if (IsNearActiveStreetlight()) streetlightGraceTimer = 0.75f;
        else streetlightGraceTimer = Mathf.Max(0f, streetlightGraceTimer - Time.deltaTime);
        bool isProtectedByStreetlight = streetlightGraceTimer > 0f;
        if (!flashlightIsOn && !isProtectedByStreetlight)
            darkTimer += Time.deltaTime;
        else
            darkTimer = Mathf.Max(0f, darkTimer - Time.deltaTime * 2f);

        if (!hasSpawnedShadow && darkTimer >= maxTimeInDark)
            SpawnShadowAttack();

        UpdateFear(flashlightIsOn, isProtectedByStreetlight);
    }

    private bool IsNearActiveStreetlight()
    {
        if (sceneLights == null) return false;

        foreach (Light sceneLight in sceneLights)
        {
            if (sceneLight == null || sceneLight.type != LightType.Point ||
                !sceneLight.enabled || !sceneLight.gameObject.activeInHierarchy ||
                !IsStreetlight(sceneLight.transform)) continue;

            Vector3 offset = transform.position - sceneLight.transform.position;
            offset.y = 0f;
            float radius = Mathf.Min(streetlightSafeRadius, sceneLight.range);
            if (offset.sqrMagnitude <= radius * radius)
                return true;
        }

        return false;
    }

    private static bool IsStreetlight(Transform lightTransform)
    {
        if (lightTransform.GetComponentInParent<StreetlightFlicker>() != null)
            return true;

        for (Transform current = lightTransform; current != null; current = current.parent)
        {
            if (current.name.IndexOf("lampadaire", System.StringComparison.OrdinalIgnoreCase) >= 0)
                return true;
        }

        return false;
    }

    public bool IsPlayerProtectedByStreetlight()
    {
        return streetlightGraceTimer > 0f;
    }

    public void ShadowLostPlayer()
    {
        if (isGameOverTriggered) return;
        hasSpawnedShadow = false;
        darkTimer = 0f;
    }

    private void SpawnShadowAttack()
    {
        hasSpawnedShadow = true;
        if (shadowPrefab == null || spawnPoint == null)
        {
            Debug.LogError("DarknessManager: cannot spawn the shadow; prefab or spawn point is missing.", this);
            return;
        }

        Vector3 spawnPosition = spawnPoint.position;
        Vector3 directionToPlayer = transform.position - spawnPosition;
        directionToPlayer.y = 0f;
        Quaternion spawnRotation = directionToPlayer.sqrMagnitude > 0.01f
            ? Quaternion.LookRotation(directionToPlayer.normalized)
            : spawnPoint.rotation;

        GameObject monster = Instantiate(shadowPrefab, spawnPosition, spawnRotation);
        monster.SetActive(true);
        ShadowStraightLine shadow = monster.GetComponent<ShadowStraightLine>();
        if (shadow != null)
            shadow.ForceSprintAttack(transform);
        else
            Debug.LogError("DarknessManager: the shadow prefab has no ShadowStraightLine component.", monster);
    }

    private void UpdateFear(bool flashlightIsOn, bool isProtectedByStreetlight)
    {
        float targetFear = flashlightIsOn || isProtectedByStreetlight
            ? darkTimer / Mathf.Max(maxTimeInDark, 0.01f) * 0.25f
            : darkTimer / Mathf.Max(maxTimeInDark, 0.01f);

        ShadowStraightLine[] shadows = FindObjectsByType<ShadowStraightLine>(FindObjectsSortMode.None);
        foreach (ShadowStraightLine shadow in shadows)
        {
            if (shadow == null || !shadow.isActiveAndEnabled) continue;
            float distance = Vector3.Distance(transform.position, shadow.transform.position);
            float proximityFear = 1f - Mathf.InverseLerp(30f, 3f, distance);
            targetFear = Mathf.Max(targetFear, proximityFear);
        }

        fear = Mathf.MoveTowards(fear, Mathf.Clamp01(targetFear), Time.deltaTime * Mathf.Max(0.1f, fearSmoothing));
        if (fearCamera == null) return;

        if (fearCamera.GetComponent<Zoom>() == null)
        {
            float pulse = Mathf.Sin(Time.time * Mathf.Lerp(1.5f, 8f, fear)) * maximumFovPulse * fear;
            fearCamera.fieldOfView = cameraStartFov + pulse;
        }

        float shake = maximumCameraShake * fear * fear;
        Vector3 offset = Random.insideUnitSphere * shake;
        fearCamera.transform.localPosition = cameraStartPosition + offset;
    }

    public void PlayerDied()
    {
        if (isGameOverTriggered) return;
        isGameOverTriggered = true;
        Invoke(nameof(LoadMenu), deathTransitionDelay);
    }

    private void LoadMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }
}
