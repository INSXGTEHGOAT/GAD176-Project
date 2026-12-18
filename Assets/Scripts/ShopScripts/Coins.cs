using UnityEngine;
using TMPro;

public class Coins : MonoBehaviour
{
    [SerializeField] private Wallet wallet;
    [SerializeField] private TMP_Text coinBalanceText;
    [SerializeField] private TMP_InputField numberInputField;
    [SerializeField] private TMP_Text uiText;

    private int coinBalance = 0;

    private void Start()
    {
        UpdateCoinUI();
        numberInputField.onValidateInput += ValidateNumberInput;
    }

    private char ValidateNumberInput(string text, int charIndex, char addedChar) //rejects any character that is not a digit
    {
        return char.IsDigit(addedChar) ? addedChar : '\0';
    }

    public void ReadIntegerInput() //exchanges the entered amount of credits for the same amount of coins
    {
        if (!int.TryParse(numberInputField.text, out int amount))
            return;

        if (amount <= 0)
        {
            uiText.text = "Enter an amount greater than 0.";
            return;
        }

        if (!wallet.SpendMoney(amount))
        {
            uiText.text = "Not enough credits!";
            return;
        }

        coinBalance += amount;

        UpdateCoinUI();

        numberInputField.text = "";

        uiText.text =
            "$" + amount +
            " exchanged for " +
            amount + " coins.";
    }

    
    private void UpdateCoinUI() //updates coin balance UI
    {
        coinBalanceText.text = coinBalance.ToString();
    }
    
    private void OnDestroy() //removes input validation listener when this component is destroyed
    {
        if (numberInputField != null)
        {
            numberInputField.onValidateInput -= ValidateNumberInput;
        }
    }
    public bool SpendCoins(int amount) //subtracts coins from the player's coin balance
    {
        if (!CanAffordCoins(amount))
        {
            Debug.Log("Not enough credits!");
            return false;
        }

        coinBalance -= amount;
        UpdateCoinUI();

        Debug.Log("Coins spent. Balance: " + coinBalance);
        return true;
    }
    public bool CanAffordCoins(int price) //checks whether the player has enough coins for a transaction
    {
        return coinBalance >= price;
    }
}