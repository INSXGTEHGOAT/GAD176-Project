using UnityEngine;
using TMPro;

public class Wallet : MonoBehaviour
{
    private int balance = 200;

    [SerializeField] private TMP_Text totalBalance;
    [SerializeField] private GameObject walletContent;

    private void Start()
    {
        UpdateBalanceUI();
        walletContent.SetActive(false);
    }

    public bool CanAfford(int price)
    {
        return balance >= price;
    }

    public void ToggleWallet()
    {
        bool isOpen = walletContent.activeSelf;

        walletContent.SetActive(!isOpen);

        Debug.Log(isOpen ? "Wallet closed" : "Wallet opened");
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