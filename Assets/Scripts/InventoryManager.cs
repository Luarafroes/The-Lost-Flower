
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    [Header("Inventory")]
    public bool HasLostFlower { get; private set; }

    [Header("Inventory UI")]
    [SerializeField] private GameObject inventoryFlowerIcon;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // Hide the flower icon when the game starts.
        inventoryFlowerIcon.SetActive(false);
    }

    public void CollectLostFlower()
    {
        HasLostFlower = true;

        // Show the flower in the inventory.
        inventoryFlowerIcon.SetActive(true);

        Debug.Log("Lost Flower added to inventory!");
    }
}
