using UnityEngine;
using TMPro;

public class ItemData : MonoBehaviour //Basically for item selection and displaying the item details in the UI
{
    [SerializeField] private Item[] items;

    private Item selectedItem;

    [SerializeField] private GameObject itemDetails;

    [SerializeField] private TMP_Text itemNameText;
    [SerializeField] private TMP_Text itemPriceText;
    [SerializeField] private TMP_Text itemReturnPriceText;
    [SerializeField] private TMP_Text itemDescriptionText;
    [SerializeField] private TMP_Text itemUseText;

    //------------------------------------------------------------------------------------------
    public void SelectItem(int selection)
    {
        if (selection < 0 || selection >= items.Length)
        {
            Debug.Log("Invalid item selection.");
            return;
        }

        selectedItem = items[selection];

        itemDetails.SetActive(true);

        UpdateItemDisplay();

        Debug.Log("Selected: " + selectedItem.GetItemName());
    }

    public void DeselectItem()
    {
        selectedItem = null;

        itemDetails.SetActive(false);

        Debug.Log("Item deselected.");
    }

    //------------------------------------------------------------------------------------------
    public bool HasSelectedItem() //bool to check if any item is selected
    {
        return selectedItem != null;
    }

    public int GetSelectedItemID()
    {
        return selectedItem.GetItemID();
    }

    public string GetSelectedItemName()
    {
        return selectedItem.GetItemName();
    }

    public int GetSelectedItemPrice()
    {
        return selectedItem.GetBuyPrice();
    }

    public int GetSelectedItemReturnPrice()
    {
        return selectedItem.GetReturnPrice();
    }

    public bool CanSelectedItemBeSold()
    {
        return selectedItem.CanBeSold();
    }

    //------------------------------------------------------------------------------------------

    private void UpdateItemDisplay()
    {
        itemNameText.text = selectedItem.GetItemName();
        itemPriceText.text = "Price " + selectedItem.GetBuyPrice() + "$";
        itemReturnPriceText.text = "Return Price " + selectedItem.GetReturnPrice() + "$";
        itemDescriptionText.text = selectedItem.GetDescription();
        itemUseText.text = selectedItem.GetUseInfo();
    }
}
