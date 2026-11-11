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


    //------------------------------------------------------------------------------------------
    public void ShowShopItems()
    {
        inventoryItems.SetActive(false);
        shopItems.SetActive(true);
    }
    //to switch between shop and inventory screens

    public void ShowInventoryItems()
    {
        shopItems.SetActive(false);
        inventoryItems.SetActive(true);
    }
    //------------------------------------------------------------------------------------------

    public void BuySelectedItem()                //called when the player clicks the "Buy" button in the shop UI
    {
        if (!itemData.HasSelectedItem())
        {
            Debug.Log("No item selected!");      //to check and tell if the player pressed buy button without selecting an item
            return;
        }

        int itemID = itemData.GetSelectedItemID();  //get the ID of the selected item from the ItemData 
        int price = itemData.GetSelectedItemPrice();


        if (inventory.IsFull())
        {

            uiUpdateText.text = "Inventory is full!";    //to tell inventory capacity 
            return;
        }


        if (!wallet.CanAfford(price))
        {
            uiUpdateText.text = "Not enough money!";     //tell whether can't afford
            return;
        }


        if (inventory.AddItem(itemID))
        {
            wallet.SpendMoney(price);
            inventoryUI.ShowItem(itemID);

            uiUpdateText.text = itemData.GetSelectedItemName() + " purchased and added to inventory!"; //successful purchase update
        }
    }

    //------------------------------------------------------------------------------------------
    public void SellSelectedItem()
    {
        if (!itemData.HasSelectedItem())
        {
            Debug.Log("No item selected!");
            return;
        }

        int itemID = itemData.GetSelectedItemID();


        if (!itemData.CanSelectedItemBeSold())
        {
            uiUpdateText.text = "This item can't be sold!"; //inform the player that the selected item can't be sold
            return;
        }


        if (!inventory.HasItem(itemID))
        {
            Debug.Log("Player does not own this item!");
            return;
        }


        if (inventory.RemoveItem(itemID))
        {
            int returnPrice = itemData.GetSelectedItemReturnPrice();

            inventoryUI.HideItem(itemID);
            wallet.EarnMoney(returnPrice);

            uiUpdateText.text = itemData.GetSelectedItemName() + " sold successfully!";
        }

    }
    
}
