using UnityEngine;

public class FoodItem : Item
{
    [SerializeField] private int energyRestore;

    public override string GetUseInfo()
    {
        return "Can be consumed to restore energy by " + energyRestore + "%.";
    }
}
