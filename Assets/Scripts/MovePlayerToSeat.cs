using UnityEngine;

public class MovePlayerToSeat : MonoBehaviour
{
    [SerializeField] private Transform playerOrigin;
    [SerializeField] private Transform seat4;
    [SerializeField] private Behaviour[] movementComponents;

    private bool hasMovedPlayer;

    // Connect this method to the player socket's Select Entered event.
    public void MoveToSeat4()
    {
        if (hasMovedPlayer || playerOrigin == null || seat4 == null)
            return;

        hasMovedPlayer = true;

        DisableMovement();

        CharacterController characterController =
            playerOrigin.GetComponent<CharacterController>();

        if (characterController != null)
            characterController.enabled = false;

        playerOrigin.SetPositionAndRotation(
            seat4.position,
            seat4.rotation);

        if (characterController != null)
            characterController.enabled = true;

        Debug.Log("Player moved to seat 4. Movement disabled.");
    }

    private void DisableMovement()
    {
        foreach (Behaviour movementComponent in movementComponents)
        {
            if (movementComponent != null)
                movementComponent.enabled = false;
        }
    }
}