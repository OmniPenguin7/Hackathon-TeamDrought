using UnityEngine;

public class PoolSideCrowdCheer : MonoBehaviour
{
    [SerializeField] private AudioSource crowdAudioSource;
    [SerializeField] private float cooldown = 3f;

    private float lastCheerTime = -999f;

    private void Awake()
    {
        if (crowdAudioSource == null)
            crowdAudioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (Time.time < lastCheerTime + cooldown)
            return;

        if (crowdAudioSource != null && crowdAudioSource.clip != null)
        {
            crowdAudioSource.Play();
            lastCheerTime = Time.time;
        }
    }
}
