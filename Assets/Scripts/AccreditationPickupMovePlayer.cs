using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class AccreditationPickupMovePlayer : MonoBehaviour
{
    [Header("Accreditation Settings")]
    [SerializeField] private XRGrabInteractable accreditation;
    [SerializeField] private Transform playerOrigin;
    [SerializeField] private Transform seat4;
    [SerializeField] private Behaviour[] movementComponents;
    [SerializeField] private float walkSpeed = 1.2f;
    [SerializeField] private float stoppingDistance = 0.05f;
    [SerializeField] private float rotationSpeed = 2f;
    [SerializeField] private float finalRotationSpeed = 30f;

    [Header("Heat audio")]
    [SerializeField] private AudioSource heatAudioSource;
    [SerializeField] private AudioClip heatAudioClip;
    [SerializeField] private float heatAudioFadeDuration = 1f;

    [Header("Ambient audio")]
    [SerializeField] private AudioSource ambientAudioSource;
    [SerializeField] private float ambientFadeDuration = 4f;
    [SerializeField] private float ambientStartEarly = 2f;

    [Header("Swimmer Group")]
    [SerializeField] private SwimmerGroupController swimmerGroup;

    private bool receivedByOfficial;
    private bool playerHasBeenMoved;
    private bool raceStarted; // Track if the race has started

    private void Awake()
    {
        if (accreditation == null)
            accreditation = GetComponent<XRGrabInteractable>();

        if (heatAudioSource != null)
        {
            heatAudioSource.playOnAwake = false;
            heatAudioSource.loop = false;
        }

        if (ambientAudioSource != null)
        {
            ambientAudioSource.playOnAwake = false;
            ambientAudioSource.loop = false;
        }
    }

    private void OnEnable()
    {
        if (accreditation != null)
            accreditation.selectEntered.AddListener(OnSelected);
    }

    private void OnDisable()
    {
        if (accreditation != null)
            accreditation.selectEntered.RemoveListener(OnSelected);
    }

    private void OnSelected(SelectEnterEventArgs eventArgs)
    {
        if (eventArgs.interactorObject is XRSocketInteractor)
        {
            receivedByOfficial = true;
            return;
        }

        if (receivedByOfficial && !playerHasBeenMoved)
            MovePlayerToSeat4();
    }

    private void MovePlayerToSeat4()
    {
        if (playerOrigin == null || seat4 == null)
        {
            Debug.LogError("Player Origin or Seat 4 is not assigned.", this);
            return;
        }

        playerHasBeenMoved = true;
        StartCoroutine(WalkPlayerToSeat4());
    }

    private IEnumerator WalkPlayerToSeat4()
    {
        foreach (Behaviour movementComponent in movementComponents)
        {
            if (movementComponent != null)
                movementComponent.enabled = false;
        }

        CharacterController characterController =
            playerOrigin.GetComponent<CharacterController>();

        if (characterController != null)
            characterController.enabled = false;

        Vector3 targetPosition = seat4.position;

        while (Vector3.Distance(playerOrigin.position, targetPosition) >
               stoppingDistance)
        {
            Vector3 direction = targetPosition - playerOrigin.position;
            direction.y = 0f;

            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation =
                    Quaternion.LookRotation(direction);

                playerOrigin.rotation = Quaternion.Slerp(
                    playerOrigin.rotation,
                    targetRotation,
                    rotationSpeed * Time.deltaTime);
            }

            playerOrigin.position = Vector3.MoveTowards(
                playerOrigin.position,
                targetPosition,
                walkSpeed * Time.deltaTime);

            yield return null;
        }

        playerOrigin.position = seat4.position;

        while (Quaternion.Angle(
                   playerOrigin.rotation,
                   seat4.rotation) > 0.5f)
        {
            playerOrigin.rotation = Quaternion.RotateTowards(
                playerOrigin.rotation,
                seat4.rotation,
                finalRotationSpeed * Time.deltaTime);

            yield return null;
        }

        playerOrigin.rotation = seat4.rotation;

        if (characterController != null)
            characterController.enabled = true;

        if (heatAudioSource != null && heatAudioClip != null)
            heatAudioSource.PlayOneShot(heatAudioClip);

        if (ambientAudioSource != null)
            ambientAudioSource.Play();

        StartCoroutine(FadeInHeatThenAmbient());

        Debug.Log("Player reached seat 4. Heat audio started.");
    }

    private IEnumerator FadeInHeatThenAmbient()
    {
        heatAudioSource.clip = heatAudioClip;
        heatAudioSource.volume = 0f;
        heatAudioSource.loop = false;
        heatAudioSource.Play();

        float elapsedTime = 0f;

        while (elapsedTime < heatAudioFadeDuration)
        {
            elapsedTime += Time.deltaTime;

            heatAudioSource.volume = Mathf.Lerp(
                0f,
                1f,
                elapsedTime / heatAudioFadeDuration);

            yield return null;
        }

        heatAudioSource.volume = 1f;

        yield return new WaitForSeconds(heatAudioClip.length);

        heatAudioSource.Stop();

        if (swimmerGroup != null)
            swimmerGroup.StartRace();

        StartCoroutine(FadeToAmbient());
    }

    private IEnumerator FadeToAmbient()
    {
        if (ambientAudioSource == null)
            yield break;

        ambientAudioSource.loop = true;
        ambientAudioSource.volume = 0f;
        ambientAudioSource.Play();

        float startingHeatVolume = heatAudioSource.volume;
        float elapsedTime = 0f;

        while (elapsedTime < ambientFadeDuration)
        {
            elapsedTime += Time.deltaTime;

            float progress = elapsedTime / ambientFadeDuration;

            heatAudioSource.volume = Mathf.Lerp(
                startingHeatVolume,
                0f,
                progress);

            ambientAudioSource.volume = Mathf.Lerp(
                0f,
                1f,
                progress);

            yield return null;
        }

        heatAudioSource.Stop();
        heatAudioSource.volume = 0f;
        ambientAudioSource.volume = 1f;
    }

    private IEnumerator PlayHeatThenAmbient()
    {
        if (heatAudioSource == null ||
            heatAudioClip == null ||
            ambientAudioSource == null ||
            ambientAudioSource.clip == null)
        {
            yield break;
        }

        heatAudioSource.Stop();
        ambientAudioSource.Stop();

        heatAudioSource.clip = heatAudioClip;
        heatAudioSource.loop = false;
        heatAudioSource.volume = 0f;
        heatAudioSource.Play();

        float elapsedTime = 0f;

        // Fade the heat announcement in.
        while (elapsedTime < heatAudioFadeDuration)
        {
            elapsedTime += Time.deltaTime;

            heatAudioSource.volume = Mathf.Lerp(
                0f,
                1f,
                elapsedTime / heatAudioFadeDuration);

            yield return null;
        }

        heatAudioSource.volume = 1f;

        // Wait until the crossfade should begin.
        float waitTime = Mathf.Max(
            0f,
            heatAudioClip.length -
            heatAudioFadeDuration -
            ambientFadeDuration);

        yield return new WaitForSeconds(waitTime);

        ambientAudioSource.loop = true;
        ambientAudioSource.volume = 0f;
        ambientAudioSource.Play();

        elapsedTime = 0f;

        // Crossfade the two audio sources.
        while (elapsedTime < ambientFadeDuration)
        {
            elapsedTime += Time.deltaTime;

            float progress = elapsedTime / ambientFadeDuration;

            heatAudioSource.volume = Mathf.Lerp(
                1f,
                0f,
                progress);

            ambientAudioSource.volume = Mathf.Lerp(
                0f,
                1f,
                progress);

            yield return null;
        }

        heatAudioSource.Stop();
        heatAudioSource.volume = 0f;
        ambientAudioSource.volume = 1f;
    }
}