using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private GameObject[] itemObjects;

    public void ShowItem(int itemID)
    {
        itemObjects[itemID].SetActive(true);
    }

    public void HideItem(int itemID)
    {
        itemObjects[itemID].SetActive(false);
    }
}

