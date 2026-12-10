using UnityEngine;

public class FoodItem : Item
{
    [SerializeField] private int energyRestore; //child class of item, future users can replace this based on aesthetic and needs
                                                //for example replacing it with potions,weapons, etc. 
    public override string GetUseInfo()
    {
        return "Can be consumed to restore energy by " + energyRestore + "%.";
    }
}
