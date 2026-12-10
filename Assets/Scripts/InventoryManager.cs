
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
        inventoryFlowerIcon.SetActive(false);
    }

    public void CollectLostFlower()
    {
        HasLostFlower = true;
        inventoryFlowerIcon.SetActive(true);

        Debug.Log("Lost Flower added to inventory!");
    }

    public void GiveLostFlower()
    {
        HasLostFlower = false;
        inventoryFlowerIcon.SetActive(false);

        Debug.Log("Lost Flower given to the mushroom!");
    }
}
