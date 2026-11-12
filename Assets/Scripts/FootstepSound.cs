using UnityEngine;

public class FootstepSound : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] audioClips;

    [SerializeField] private float stepDistance = 1.5f;
    [SerializeField] private float movementThreshold = 0.01f;
    [SerializeField] private float stopDelay = 0.15f;

    private Vector3 lastStepPosition;
    private Vector3 previousPosition;
    private float timeSinceMovement;

    private void Start()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        lastStepPosition = transform.position;
        previousPosition = transform.position;
    }

    private void Update()
    {
        if (audioSource == null || audioClips == null || audioClips.Length == 0)
            return;

        Vector3 currentPosition = transform.position;
        float movement = Vector3.Distance(previousPosition, currentPosition);

        // If movement is tiny, treat it as not walking
        if (movement < movementThreshold)
        {
            timeSinceMovement += Time.deltaTime;

            if (timeSinceMovement >= stopDelay && audioSource.isPlaying)
            {
                audioSource.Stop();
            }

            previousPosition = currentPosition;
            return;
        }

        timeSinceMovement = 0f;
        previousPosition = currentPosition;

        // Only play when enough distance has been covered
        if (Vector3.Distance(lastStepPosition, currentPosition) >= stepDistance)
        {
            audioSource.pitch = Random.Range(0.8f, 1.2f);
            audioSource.clip = audioClips[Random.Range(0, audioClips.Length)];
            audioSource.Play();

            lastStepPosition = currentPosition;
        }
    }
}
