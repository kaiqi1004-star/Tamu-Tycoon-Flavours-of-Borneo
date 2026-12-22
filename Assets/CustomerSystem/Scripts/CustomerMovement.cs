using UnityEngine;

public class CustomerMovement : MonoBehaviour
{
    public Transform counterPoint;
    public float moveSpeed = 2f;

    private Animator animator;
    private bool hasArrived = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        animator.SetBool("IsWalking", true);
    }

    void Update()
    {
        if (hasArrived)
            return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            new Vector3(counterPoint.position.x,
                        transform.position.y,
                        transform.position.z),
            moveSpeed * Time.deltaTime
        );

        if (Mathf.Abs(transform.position.x - counterPoint.position.x) < 0.05f)
        {
            hasArrived = true;
            animator.SetBool("IsWalking", false);
        }
    }
}
