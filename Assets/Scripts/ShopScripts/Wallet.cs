using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Wallet : MonoBehaviour
{
    [SerializeField] private Button wallet;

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

    public void OpenWallet()
    {
        Debug.Log("Wallet is displayed");
        walletContent.SetActive (true);

    }

    public void CloseWallet()
    {
        Debug.Log("Wallet is displayed");
        walletContent.SetActive(false);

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




