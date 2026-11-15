using UnityEngine;

public class PlayAudioOnPlayerEnter : MonoBehaviour
{
    [SerializeField] private AudioClip audioClip;
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private bool playOnlyOnce = true;

    private AudioSource audioSource;
    private bool hasPlayed;

    private void Awake()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 1f;
        audioSource.clip = audioClip;
    }

    private void OnTriggerEnter(Collider other)
    {
        GameObject player = other.transform.root.gameObject;

        if (!player.CompareTag(playerTag))
            return;

        if (playOnlyOnce && hasPlayed)
            return;

        if (audioClip == null)
        {
            Debug.LogWarning("No audio clip assigned to " + gameObject.name);
            return;
        }

        audioSource.PlayOneShot(audioClip);
        hasPlayed = true;
    }
}
