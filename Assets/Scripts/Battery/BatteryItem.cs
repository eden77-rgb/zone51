using UnityEngine;

public class BatteryItem : MonoBehaviour
{
    [Header("Animation (Opt)")]
    public bool rotate = true;
    public float rotationSpeed = 50f;

    public bool floatItem = true;
    public float floatAmplitude = 0.2f;
    public float floatSpeed = 2f;

    public Light auraLight;
    public float pulseSpeed = 4f;
    public float minIntensity = 0.5f;
    public float maxIntensity = 1.5f;

    private Vector3 startPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (rotate)
        {
            transform.Rotate(Vector3.forward * rotationSpeed * Time.deltaTime);
        }

        if (floatItem)
        {
            float newY = startPosition.y + Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;

            transform.position = new Vector3(transform.position.x, newY, transform.position.z);
        }

        if (auraLight != null)
        {
            float t = Mathf.PingPong(Time.time * pulseSpeed, 1f);
            auraLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, t);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            FlashlightBattery playerBattery = other.GetComponentInChildren<FlashlightBattery>();
            if (playerBattery != null)
                playerBattery.Recharge();

            Destroy(gameObject);
        }
    }
}
