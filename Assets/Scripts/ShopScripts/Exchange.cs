using UnityEngine;


public class Exchange : MonoBehaviour
{
    [SerializeField] private GameObject exchangePanel;
    [SerializeField] private Cashier cashier;


    private void Start()
    {
        exchangePanel.SetActive(false);
    }

    public void OpenExchangeUI()
    {
        exchangePanel.SetActive(true);
        Debug.Log("Exchange Panel opened.");

        cashier.CloseRespondMenuPanel();
    }

    public void CloseExchangeUI()
    {
        exchangePanel.SetActive(false);
        Debug.Log("Exchange Panel closed.");

        cashier.RespondMenuPanel();
    }
}
