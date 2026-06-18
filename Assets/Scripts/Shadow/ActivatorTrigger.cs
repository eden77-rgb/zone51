using UnityEngine;

public class ActivatorTrigger : MonoBehaviour
{
    [Header("Configuration")]
    public GameObject shadowMonster;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {}

    // Update is called once per frame
    void Update() {}

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            print("COLLIDE TRIGGER");
            shadowMonster.SetActive(true);
        }

        Destroy(gameObject);
    }
}
