using UnityEngine;
using TMPro;

public class Wallet : MonoBehaviour
{
    private int balance = 100;

    [SerializeField] private TMP_Text totalBalance;


    private void Start()
    {
        UpdateBalanceUI();
    }


    public bool CanAfford(int price)
    {
        return balance >= price;
    }


    public bool SpendMoney(int amount)
    {
        if (!CanAfford(amount))
        {
            Debug.Log("Not enough money!");
            return false;
        }

        balance -= amount;

        UpdateBalanceUI();

        Debug.Log("Money spent. Balance: " + balance);

        return true;
    }


    public void EarnMoney(int amount)
    {
        balance += amount;

        UpdateBalanceUI();

        Debug.Log("Money earned. Balance: " + balance);
    }


    private void UpdateBalanceUI()
    {
        totalBalance.text = balance.ToString();
    }
}




