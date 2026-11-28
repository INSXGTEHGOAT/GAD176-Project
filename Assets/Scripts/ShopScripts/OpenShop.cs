using UnityEngine;

public class OpenShop : MonoBehaviour
{
    [SerializeField] private GameObject shopPanel;

    [SerializeField] private Cashier cashier;
    private void Start()
    {
        shopPanel.SetActive(false);
    }

    public void OpenShopUI()
    {
        shopPanel.SetActive(true);
        Debug.Log("Shop opened.");

        cashier.CloseRespondMenuPanel();
    }

    public void CloseShopUI()
    {
        shopPanel.SetActive(false);
        Debug.Log("Shop closed.");

        cashier.RespondMenuPanel();
    }
}
