using System.Collections;
using UnityEngine;

public class PlayAudioInArea : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private AudioClip audioClip;
    [SerializeField] private float fadeInDuration = 5f;
    [SerializeField] private bool playOnlyOnce = true;

    private AudioSource audioSource;
    private BoxCollider area;
    private bool playerWasInside;
    private bool hasPlayed;
    private Coroutine fadeCoroutine;

    private void Awake()
    {
        area = GetComponent<BoxCollider>();

        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;
    }

    private void Update()
    {
        if (player == null || audioClip == null || area == null)
            return;

        Bounds bounds = area.bounds;
        Vector3 playerPosition = player.position;

        bool playerIsInside =
            playerPosition.x >= bounds.min.x &&
            playerPosition.x <= bounds.max.x &&
            playerPosition.z >= bounds.min.z &&
            playerPosition.z <= bounds.max.z;

        if (playerIsInside && !playerWasInside)
        {
            if (!playOnlyOnce || !hasPlayed)
            {
                StartAudioFadeIn();
                hasPlayed = true;
            }
        }

        playerWasInside = playerIsInside;
    }

    private void StartAudioFadeIn()
    {
        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        fadeCoroutine = StartCoroutine(FadeInAudio());
    }

    private IEnumerator FadeInAudio()
    {
        audioSource.clip = audioClip;
        audioSource.volume = 0f;
        audioSource.Play();

        float elapsedTime = 0f;

        while (elapsedTime < fadeInDuration)
        {
            elapsedTime += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(0f, 1f, elapsedTime / fadeInDuration);
            yield return null;
        }

        audioSource.volume = 1f;
        fadeCoroutine = null;
    }
}