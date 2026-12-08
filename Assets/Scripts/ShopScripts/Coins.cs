using UnityEngine;
using TMPro;

public class Coins : MonoBehaviour
{
    [SerializeField] private Wallet wallet;
    [SerializeField] private TMP_Text coinBalanceText;

    [SerializeField] private TMP_InputField numberInputField;

    [SerializeField] private TMP_Text uiText;

    private int coinBalance = 0;

    public void ReadIntegerInput()
    {
        if (int.TryParse(numberInputField.text, out int amount))
        {
            if (amount <= 0)
            {
                Debug.LogWarning("Enter an amount greater than 0.");
                return;
            }

            Debug.Log("Valid integer entered: " + amount);

            if (wallet.SpendMoney(amount))
            {
                coinBalance += amount;
                UpdateCoinUI();

                numberInputField.text = "";

                uiText.text = "$" + amount + " exchanged for " + amount + " coins.";
            }
            else
            {
                uiText.text = "Not enough credits!";    
                return;
            }
        }
        else
        {
            Debug.LogWarning("Field was empty or contained an invalid number.");
        }
    }

    private void UpdateCoinUI()
    {
        coinBalanceText.text = coinBalance.ToString();
    }
}
