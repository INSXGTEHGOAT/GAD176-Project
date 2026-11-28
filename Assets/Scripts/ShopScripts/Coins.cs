using UnityEngine;
using TMPro;

public class Coins : MonoBehaviour
{
    [SerializeField] private Wallet wallet;
    [SerializeField] private TMP_Text coinBalanceText;

    private int coinBalance = 0;

    public void HandleExchangeButtonClick(int buttonID)
    {
        int amount = buttonID switch
        {
            0 => 1,   //$1 button
            1 => 2,   //$2 button
            2 => 5,   //$5 button
            _ => 0
        };

        if (amount == 0)
        {
            Debug.LogWarning("Unrecognized button ID: " + buttonID);
            return;
        }

        if (wallet.SpendMoney(amount))
        {
            coinBalance += amount;
            UpdateCoinUI();

            Debug.Log("$" + amount + " exchanged for " + amount + " coins.");
        }
        else
        {
            Debug.Log("Not enough money to exchange!");
        }
    }

    private void UpdateCoinUI()
    {
        coinBalanceText.text = coinBalance.ToString();
    }
}
