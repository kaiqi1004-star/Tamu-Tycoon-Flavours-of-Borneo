using UnityEngine;

public class CustomerSetupManager : MonoBehaviour
{
    [System.Serializable]
    public class CustomerSetup
    {
        [Header("Customer")]
        public CustomerMovement customer;

        [Header("Movement Points")]
        public Transform counterPoint;
        public Transform exitPoint;
        public Transform spawnPoint;

        [Header("Customer UI")]
        public CustomerSatisfaction satisfaction;
        public CustomerUIFollow satisfactionUI;
        public CustomerUIFollow bubbleFollow;
    }

    [Header("Customer Setups")]
    public CustomerSetup[] customerSetups;

    void Awake()
    {
        SetupAllCustomers();
    }

    public void SetupAllCustomers()
    {
        foreach (CustomerSetup setup in customerSetups)
        {
            if (setup == null || setup.customer == null)
                continue;

            CustomerMovement customer = setup.customer;

            // Assign movement points
            customer.counterPoint = setup.counterPoint;
            customer.exitPoint = setup.exitPoint;
            customer.spawnPoint = setup.spawnPoint;

            // Assign satisfaction
            customer.satisfaction = setup.satisfaction;

            // Assign order bubble
            customer.bubbleFollow = setup.bubbleFollow;

            // Connect satisfaction component
            if (setup.satisfaction != null)
            {
                setup.satisfaction.uiFollow = setup.satisfactionUI;
                setup.satisfaction.bubbleFollow = setup.bubbleFollow;
            }

            // Connect UI to the correct customer
            if (setup.satisfactionUI != null)
            {
                setup.satisfactionUI.customer = customer.transform;
            }

            if (setup.bubbleFollow != null)
            {
                setup.bubbleFollow.customer = customer.transform;
            }

            Debug.Log(
                "Customer setup completed: " + customer.name
            );
        }
    }
}
