using UnityEngine;

public class SwimmerNpc : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private float moveSpeed = 1.5f;
    [SerializeField] private float rotationSpeed = 8f;
    [SerializeField] private float stoppingDistance = 0.1f;

    private Transform destination;
    private bool walking;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (animator == null)
        {
            Debug.LogError("No Animator found on " + name, this);
            return;
        }

        animator.applyRootMotion = false;
        animator.SetBool("Walking", false);
        animator.SetBool("InLine", false);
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
        if (target == null)
        {
            Debug.LogError("A swimmer received a null destination.", this);
            return;
        }

        destination = target;

        if (animator != null)
            animator.SetBool("InLine", false);
    }

    public void SetLineIdle()
    {
        destination = null;
        SetWalking(false);

        if (animator != null)
            animator.SetBool("InLine", true);
    }

    private void SetWalking(bool value)
    {
        if (walking == value)
            return;

        walking = value;

        if (animator != null)
            animator.SetBool("Walking", walking);
    }

    public void FaceTarget(Transform target)
    {
        if (target == null)
            return;

        Vector3 direction = target.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude <= 0.001f)
            return;

        transform.rotation = Quaternion.LookRotation(direction);
    }
}