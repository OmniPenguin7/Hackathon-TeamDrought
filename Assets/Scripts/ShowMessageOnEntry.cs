using UnityEngine;
using UnityEngine.UI;

public class ShowMessageOnEntry : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private BoxCollider triggerArea;
    [SerializeField] private Text message;

    private bool playerWasInside;

    private void Start()
    {
        if (triggerArea == null)
            triggerArea = GetComponent<BoxCollider>();

        if (player == null && Camera.main != null)
            player = Camera.main.transform;

        if (message != null)
            message.gameObject.SetActive(false);

        Debug.Log(
            "Message trigger started. Player: " +
            (player != null ? player.name : "MISSING") +
            ", Area: " +
            (triggerArea != null ? triggerArea.name : "MISSING") +
            ", Message: " +
            (message != null ? message.gameObject.name : "MISSING"),
            this);
    }

    private void Update()
    {
        if (player == null || triggerArea == null || message == null)
            return;

        bool playerIsInside = IsPlayerInsideArea();

        if (playerIsInside && !playerWasInside)
        {
            message.gameObject.SetActive(true);
            Debug.Log("Player entered message area. Message activated.", this);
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