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

        Debug.Log(
            name + " moving to " + target.name,
            this);
    }

    public void StopMoving()
    {
        destination = null;
        SetWalking(false);
    }

    private void SetWalking(bool value)
    {
        if (walking == value)
            return;

        walking = value;

        if (animator == null)
            return;

        if (!HasWalkingParameter())
        {
            Debug.LogError(
                "The Animator on " + name +
                " does not contain a Boolean parameter named Walking.",
                animator);

            return;
        }

        animator.SetBool("Walking", walking);

        Debug.Log(
            name + " Walking parameter set to " + walking,
            this);
    }

    private bool HasWalkingParameter()
    {
        foreach (AnimatorControllerParameter parameter in animator.parameters)
        {
            if (parameter.name == "Walking" &&
                parameter.type == AnimatorControllerParameterType.Bool)
            {
                return true;
            }
        }

        return false;
    }
}