
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    [Header("Inventory")]
    public bool HasLostFlower { get; private set; }
    public bool HasKey { get; private set; }

    [Header("Inventory UI")]
    [SerializeField] private GameObject inventoryFlowerIcon;
    [SerializeField] private GameObject inventoryKeyIcon;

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
        inventoryKeyIcon.SetActive(false);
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

    public void CollectKey()
    {
        HasKey = true;
        inventoryKeyIcon.SetActive(true);

        Debug.Log("Key added to inventory!");
    }

    public void UseKey()
    {
        HasKey = false;
        inventoryKeyIcon.SetActive(false);

        Debug.Log("Key used!");
    }
}
