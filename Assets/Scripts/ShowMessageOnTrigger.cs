using UnityEngine;

public class ShowMessageOnTrigger : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private BoxCollider triggerArea;
    [SerializeField] private GameObject message;

    private bool playerWasInside;

    private void Start()
    {
        if (triggerArea == null)
            triggerArea = GetComponent<BoxCollider>();

        if (player == null && Camera.main != null)
            player = Camera.main.transform;

        if (player == null)
            Debug.LogError("Player is not assigned.", this);

        if (triggerArea == null)
            Debug.LogError("Trigger Area is not assigned.", this);

        if (message == null)
            Debug.LogError("Message is not assigned.", this);

        if (message != null)
            message.SetActive(false);

        Debug.Log(
            "Message trigger setup - Player: " +
            (player != null ? player.name : "MISSING") +
            ", Area: " +
            (triggerArea != null ? triggerArea.name : "MISSING") +
            ", Message: " +
            (message != null ? message.name : "MISSING"),
            this);
    }

    private void Update()
    {
        if (player == null || triggerArea == null || message == null)
            return;

        bool playerIsInside = IsPlayerInsideArea();

        if (playerIsInside != playerWasInside)
        {
            Debug.Log(
                playerIsInside
                    ? "Player entered the message area."
                    : "Player left the message area.",
                this);
        }

        if (playerIsInside && !playerWasInside)
        {
            message.SetActive(true);
            Debug.Log("Simulation message activated.", this);
        }

        playerWasInside = playerIsInside;
    }

    private bool IsPlayerInsideArea()
    {
        Vector3 localPosition =
            triggerArea.transform.InverseTransformPoint(player.position) -
            triggerArea.center;

        Vector3 halfSize = triggerArea.size * 0.5f;

        return Mathf.Abs(localPosition.x) <= halfSize.x &&
               Mathf.Abs(localPosition.z) <= halfSize.z;
    }
}