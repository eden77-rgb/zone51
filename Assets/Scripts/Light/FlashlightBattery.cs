using UnityEngine;
using UnityEngine.UI;

public class FlashlightBattery : MonoBehaviour
{
    [Header("Light")]
    public Light flashlight;

    [Header("UI")]
    public Image batteryBarImage;

    [Header("Battery")] 
    public float maxBattery = 100f;
    private float currentBattery;
    public float drainRate = 1f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentBattery = maxBattery;
        UpdateUI();
    }

    // Update is called once per frame
    void Update()
    {
        //print("[BATTERY]: %" + currentBattery);

        if (currentBattery <= 0)
        {
            if (flashlight != null && flashlight.enabled)
            {
                flashlight.enabled = false;
            }
            return;
        }

        if (flashlight != null && flashlight.enabled && currentBattery > 0)
        {
            currentBattery -= drainRate * Time.deltaTime;

            if (currentBattery <= 0)
            { 
                currentBattery = 0;
                flashlight.enabled = false;
            }

            UpdateUI();
        }
    }

    void UpdateUI()
    {
        if (batteryBarImage != null && maxBattery > 0f)
            batteryBarImage.fillAmount = currentBattery / maxBattery;
    }

    public void Recharge()
    {
        currentBattery = maxBattery;
        UpdateUI();
    }
}
