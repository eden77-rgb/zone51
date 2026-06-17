using UnityEngine;

public class LightController : MonoBehaviour
{
    public KeyCode actionKey = KeyCode.F;
    public Light lamp;

    private bool isEnable = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(actionKey))
        {   
            isEnable = !isEnable;
            lamp.enabled = isEnable;

            // print("[DEBUG]: F press, isEnable: " + isEnable);
        }
    }
}
