using UnityEngine;

public class ShowMessageOnEntry : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private BoxCollider triggerArea;
    [SerializeField] private GameObject message;
    [SerializeField] private bool showOnlyOnce = true;

    private bool playerWasInside;
    private bool hasShownMessage;

    private void Start()
    {
        if (triggerArea == null)
            triggerArea = GetComponent<BoxCollider>();

        if (player == null && Camera.main != null)
            player = Camera.main.transform;

        if (message != null)
            message.SetActive(false);
    }

    private void Update()
    {
        if (player == null || triggerArea == null || message == null)
            return;

        if (showOnlyOnce && hasShownMessage)
            return;

        bool playerIsInside = IsPlayerInsideArea();

        if (playerIsInside && !playerWasInside)
        {
            message.SetActive(true);
            hasShownMessage = true;

            Debug.Log("Player entered message area.", this);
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