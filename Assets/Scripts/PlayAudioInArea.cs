using UnityEngine;

public class PlayAudioInArea : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private AudioClip audioClip;
    [SerializeField] private bool playOnlyOnce = true;

    private AudioSource audioSource;
    private BoxCollider area;
    private bool playerWasInside;
    private bool hasPlayed;

    private void Awake()
    {
        area = GetComponent<BoxCollider>();

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 1f;
    }

    private void Update()
    {
        if (player == null || audioClip == null || area == null)
            return;

        bool playerIsInside = area.bounds.Contains(player.position);

        if (playerIsInside && !playerWasInside)
        {
            if (!playOnlyOnce || !hasPlayed)
            {
                audioSource.PlayOneShot(audioClip);
                hasPlayed = true;
            }
        }

        playerWasInside = playerIsInside;
    }
}