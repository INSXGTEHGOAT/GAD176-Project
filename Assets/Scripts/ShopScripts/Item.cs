using UnityEngine;

public class Item : MonoBehaviour
{
    [SerializeField] protected int itemID;
    [SerializeField] protected string itemName;
    [SerializeField] protected int itemPrice;
    [SerializeField] protected int itemReturnPrice;
    [SerializeField] protected string itemDescription;
    [SerializeField] protected bool canBeSold;

    public int GetItemID()
    {
        return itemID;
    }

    public string GetItemName()
    {
        return itemName;
    }

    public int GetBuyPrice()
    {
        return itemPrice;
    }

    public int GetReturnPrice()
    {
        return itemReturnPrice;
    }

    public string GetDescription()
    {
        return itemDescription;
    }

    public bool CanBeSold()
    {
        return canBeSold;
    }

    public virtual string GetUseInfo()
    {
        return "No special use.";
    }

}
