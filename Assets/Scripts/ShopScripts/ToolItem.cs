using UnityEngine;

public class ToolItem : Item
{
    [SerializeField] private int attackPower;

    public override string GetUseInfo()
    {
        return "Has an attack power of " + attackPower + "% more than the enemy's power.";
    }
}
