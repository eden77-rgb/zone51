using UnityEngine;
using UnityEngine.SceneManagement;

public class DarknessManager : MonoBehaviour
{
    [Header("Light & Survival time")]
    public Light flashlight;
    public float maxTimeInDark = 8f;

    [Header("Shadow")]
    public GameObject shadowPrefab;
    public Transform spawnPoint;

    private float darkTimer = 0f;
    private bool isGameOverTriggered = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (flashlight == null) Debug.LogError("[DEBUG] Flashlight");
        if (shadowPrefab == null) Debug.LogError("[DEBUG] Shadow Prefab");
        if (spawnPoint == null) Debug.LogError("[DEBUG] Spawn Point");
    }

    // Update is called once per frame
    void Update()
    {
        if (isGameOverTriggered) return;

        bool isInDarkness = (!flashlight.enabled || !flashlight.gameObject.activeSelf);

        if (isInDarkness)
        {
            darkTimer += Time.deltaTime;
            
            float tempsRestant = Mathf.Max(0f, maxTimeInDark - darkTimer);
            //Debug.LogWarning($"[DEBUG] Darkness time left : {tempsRestant.ToString("F1")}s");

            if (darkTimer >= maxTimeInDark)
            {
                TriggerDarknessDeath();
            }
        }

        else
        {
            darkTimer = Mathf.Max(0f, darkTimer - Time.deltaTime);
            //Debug.Log($"[DEBUG] Light is back : {darkTimer.ToString("F1")}s");
        }
    }

    void TriggerDarknessDeath()
    {
        isGameOverTriggered = true;
        //Debug.LogError("[DEBUG] timer end");

        if (shadowPrefab != null && spawnPoint != null)
        {
            Vector3 positionDeSpawn = spawnPoint.position;
            Quaternion rotationDeSpawn = spawnPoint.rotation;

            GameObject monster = Instantiate(shadowPrefab, positionDeSpawn, rotationDeSpawn);
            //Debug.LogWarning($"[DEBUG] Shadow spawn : {positionDeSpawn}");

            ShadowStraightLine monsterScript = monster.GetComponent<ShadowStraightLine>();
            if (monsterScript != null)
            {
                monsterScript.ForceSprintAttack(transform);
            }
            else
            {
                //Debug.LogError("[DEBUG]Prefab Shadow");
            }
        }
    }

    public void PlayerDied()
    {
        // Debug.LogError("[DEBUG] Die");
        Invoke(nameof(RestartGame), 2f);
    }

    void RestartGame()
    {
        // Debug.Log("[DEBUG] Respawn ");
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}

