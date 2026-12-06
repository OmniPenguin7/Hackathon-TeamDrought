using UnityEngine;

public class OfficialMover : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private float moveSpeed = 1.2f;
    [SerializeField] private float rotationSpeed = 5f;
    [SerializeField] private float stoppingDistance = 0.1f;

    private Transform destination;
    private bool walking;
    private bool startAnnouncementPlaying;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (animator != null)
            animator.SetBool("Walking", false);
    }

    private void Update()
    {
        if (destination == null)
        {
            SetWalking(false);
            return;
        }

        Vector3 targetPosition = destination.position;
        targetPosition.y = transform.position.y;

        Vector3 direction = targetPosition - transform.position;

        if (direction.magnitude <= stoppingDistance)
        {
            SetWalking(false);
            return;
        }

        SetWalking(true);

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime);

        direction.y = 0f;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime);
        }
    }

    public void MoveTo(Transform target)
    {
        destination = target;
    }

    private void SetWalking(bool value)
    {
        if (walking == value)
            return;

        walking = value;

        if (animator != null)
            animator.SetBool("Walking", walking);
    }
}