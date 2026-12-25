using UnityEngine;

public class CustomerMovement : MonoBehaviour
{
    [Header("Movement")]
    public Transform counterPoint;
    public Transform exitPoint;
    public Transform spawnPoint;
    public float moveSpeed = 2f;

    [Header("Customer Components")]
    public CustomerSatisfaction satisfaction;
    public CustomerUIFollow bubbleFollow;

    private Animator animator;
    private CustomerSpawner spawner;
    private OrderData currentOrder;
    private OrderBubbleUI orderBubbleUI;

    public OrderData CurrentOrder => currentOrder;

    private bool hasArrived = false;
    private bool isLeaving = false;
    private bool isActiveCustomer = false;

    void Awake()
    {
        animator = GetComponent<Animator>();

        if (bubbleFollow != null)
            orderBubbleUI = bubbleFollow.GetComponent<OrderBubbleUI>();
    }

    public void StartCustomer(OrderData order, CustomerSpawner customerSpawner)
    {
        currentOrder = order;
        spawner = customerSpawner;

        hasArrived = false;
        isLeaving = false;
        isActiveCustomer = true;

        if (spawnPoint != null)
            transform.position = spawnPoint.position;

        gameObject.SetActive(true);

        if (animator != null)
            animator.SetBool("IsWalking", true);
    }

    void Update()
    {
        if (!isActiveCustomer)
            return;

        if (isLeaving)
        {
            MoveToPoint(exitPoint);

            if (exitPoint != null &&
                Mathf.Abs(transform.position.x - exitPoint.position.x) < 0.05f)
            {
                FinishCustomer();
            }

            return;
        }

        if (hasArrived)
            return;

        MoveToPoint(counterPoint);

        if (counterPoint != null &&
            Mathf.Abs(transform.position.x - counterPoint.position.x) < 0.05f)
        {
            hasArrived = true;

            CustomerFoodService foodService =
                FindAnyObjectByType<CustomerFoodService>();

            if (foodService != null)
            {
                foodService.SetCustomer(this);
            }

            if (animator != null)
                animator.SetBool("IsWalking", false);

            if (bubbleFollow != null && currentOrder != null)
            {
                if (orderBubbleUI != null)
                {
                    orderBubbleUI.ShowOrder(currentOrder);
                }
                else
                {
                    Debug.LogError("OrderBubbleUI not found!");
                }

                bubbleFollow.ShowSlider();
            }

            if (satisfaction != null)
                satisfaction.StartWaiting(this);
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
        if (isLeaving || !isActiveCustomer)
            return;

        isLeaving = true;

        if (animator != null)
            animator.SetBool("IsWalking", true);
    }

    public void LeaveAfterOrderComplete()
    {
        LeaveAfterTimeout();
    }

    void FinishCustomer()
    {
        if (!isActiveCustomer)
            return;

        isActiveCustomer = false;

        if (bubbleFollow != null)
            bubbleFollow.HideSlider();

        if (spawner != null)
            spawner.CustomerFinished(this);
    }
}
