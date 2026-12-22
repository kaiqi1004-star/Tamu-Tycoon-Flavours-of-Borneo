using UnityEngine;

public class CustomerMovement : MonoBehaviour
{
    public Transform counterPoint;
    public Transform exitPoint;
    public float moveSpeed = 2f;

    public CustomerSatisfaction satisfaction;

    private Animator animator;
    private bool hasArrived = false;
    private bool isLeaving = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        animator.SetBool("IsWalking", true);
    }

    void Update()
    {
        if (isLeaving)
        {
            MoveToPoint(exitPoint);

            if (Mathf.Abs(transform.position.x - exitPoint.position.x) < 0.05f)
            {
                Debug.Log("Customer left. Order cancelled.");
                gameObject.SetActive(false);
            }

            return;
        }

        if (hasArrived)
            return;

        MoveToPoint(counterPoint);

        if (Mathf.Abs(transform.position.x - counterPoint.position.x) < 0.05f)
        {
            hasArrived = true;

            animator.SetBool("IsWalking", false);

            if (satisfaction != null)
            {
                satisfaction.StartWaiting(this);
            }
        }
    }

    void MoveToPoint(Transform target)
    {
        if (target == null)
            return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            new Vector3(
                target.position.x,
                transform.position.y,
                transform.position.z
            ),
            moveSpeed * Time.deltaTime
        );
    }

    public void LeaveAfterTimeout()
    {
        if (isLeaving)
            return;

        isLeaving = true;
        animator.SetBool("IsWalking", true);
    }
}
