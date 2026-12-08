using UnityEngine;
using TMPro;

public class ShopManager : MonoBehaviour
{
    [SerializeField] private GameObject shopItems;
    [SerializeField] private GameObject inventoryItems;

    [SerializeField] private Wallet wallet;
    [SerializeField] private ItemData itemData;

    [SerializeField] private Inventory inventory;
    [SerializeField] private InventoryUI inventoryUI;

    [SerializeField] private TMP_Text uiUpdateText;


    // ------------------------------------------------------------methods to toggle between shop/inventory 

    public void ShowShopItems()
    {
        inventoryItems.SetActive(false);
        shopItems.SetActive(true);
    }


    public void ShowInventoryItems()
    {
        shopItems.SetActive(false);
        inventoryItems.SetActive(true);
    }


    // ------------------------------------------------------------methods to buy and sell items
    

    public void BuySelectedItem()
    {
        if (!itemData.HasSelectedItem())
        {
            uiUpdateText.text = "Select an item first!";
            return;
        }

        int itemID = itemData.GetSelectedItemID();
        int price = itemData.GetSelectedItemPrice();


        if (inventory.IsFull())
        {
            uiUpdateText.text = "Inventory is full!";
            return;
        }


        if (!wallet.CanAfford(price))
        {
            uiUpdateText.text = "Not enough credits!";
            return;
        }


        if (inventory.AddItem(itemID))
        {
            wallet.SpendMoney(price);

            int quantity = inventory.GetQuantity(itemID);

            inventoryUI.UpdateItemQuantity(itemID, quantity);

            uiUpdateText.text =
                itemData.GetSelectedItemName() +
                " purchased! Quantity: " +
                quantity;
        }
    }


    public void SellSelectedItem()
    {
        if (!itemData.HasSelectedItem())
        {
            uiUpdateText.text = "Select an item first!";
            return;
        }

        int itemID = itemData.GetSelectedItemID();


        if (!itemData.CanSelectedItemBeSold())
        {
            uiUpdateText.text = "This item can't be sold!";
            return;
        }


        if (!inventory.HasItem(itemID))
        {
            uiUpdateText.text = "You don't own this item!";
            return;
        }


        if (inventory.RemoveItem(itemID))
        {
            int returnPrice =
                itemData.GetSelectedItemReturnPrice();

            wallet.EarnMoney(returnPrice);

            int quantity =
                inventory.GetQuantity(itemID);

            inventoryUI.UpdateItemQuantity(
                itemID,
                quantity
            );

            uiUpdateText.text =
                itemData.GetSelectedItemName() +
                " sold! Quantity remaining: " +
                quantity;
        }
    }
}