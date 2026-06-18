using UnityEngine;

public class AmbientManager: MonoBehaviour
{
    [Header("Audio & State")]
    public AudioSource outsideAudioSource;
    public AudioSource insideAudioSource;

    public bool isInside = false;
    private bool lastInsideState;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lastInsideState = isInside;

        outsideAudioSource.Play();
        insideAudioSource.Play();

        ApplyVolumes();
    }

    // Update is called once per frame
    void Update()
    {
        if (isInside != lastInsideState)
        {
            ApplyVolumes();
            lastInsideState = isInside;
        }
    }

    void ApplyVolumes()
    {
        if (isInside)
        {
            insideAudioSource.volume = 0.5f;
            outsideAudioSource.volume = 0f;
        }

        else
        {
            outsideAudioSource.volume = 0.5f;
            insideAudioSource.volume = 0f;
        }
    }
}
