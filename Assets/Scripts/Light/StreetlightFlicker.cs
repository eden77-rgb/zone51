using System.Collections;
using UnityEngine;

public class StreetlightFlicker : MonoBehaviour
{
    [Header("Light")]
    public GameObject lamp;
    private bool isEnable = true;

    [Header("Time")]
    public float minWaitTime = 0.05f;
    public float maxWaitTime = 0.4f;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip buzzingSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource.clip = buzzingSound;
        audioSource.loop = true;
        audioSource.Play();

        StartCoroutine(FlickerRoutine());
    }

    // Update is called once per frame
    void Update() {}

    // https://docs.unity3d.com/Manual/Coroutines.html
    IEnumerator FlickerRoutine()
    {
        while (true)
        {
            isEnable = !isEnable;
            lamp.SetActive(isEnable);

            audioSource.mute = !isEnable;

            float randomTime = Random.Range(minWaitTime, maxWaitTime);
            yield return new WaitForSeconds(randomTime);
        }
    }
}
