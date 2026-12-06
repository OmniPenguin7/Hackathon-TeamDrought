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

    [Header("Heat audio")]
    [SerializeField] private AudioSource heatAudioSource;
    [SerializeField] private AudioClip heatAudioClip;

    private bool receivedByOfficial;
    private bool playerHasBeenMoved;

    private void Awake()
    {
        if (accreditation == null)
            accreditation = GetComponent<XRGrabInteractable>();

        if (heatAudioSource != null)
        {
            heatAudioSource.playOnAwake = false;
            heatAudioSource.loop = false;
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

        playerOrigin.SetPositionAndRotation(
            seat4.position,
            seat4.rotation);

        if (characterController != null)
            characterController.enabled = true;

        if (heatAudioSource != null && heatAudioClip != null)
            heatAudioSource.PlayOneShot(heatAudioClip);

        Debug.Log("Player reached seat 4. Heat audio started.");
    }
}