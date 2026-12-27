using UnityEngine;

public class FlashLightController : MonoBehaviour
{
    [Header("Light & Action")]
    public Light lamp;
    public KeyCode actionKey = KeyCode.F;


    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip clickSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(actionKey))
        {
            if (lamp == null)
                return;

            lamp.enabled = !lamp.enabled;

            if (audioSource != null && clickSound != null)
                audioSource.PlayOneShot(clickSound);

            // print("[DEBUG]: F press, isEnable: " + isEnable);
        }
    }
}
