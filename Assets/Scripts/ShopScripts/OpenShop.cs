using UnityEngine;

public class OpenShop : MonoBehaviour
{
    [SerializeField] private GameObject shopPanel;

    private void Start()
    {
        shopPanel.SetActive(false);
    }

    public void OpenShopUI()
    {
        shopPanel.SetActive(true);
        Debug.Log("Shop opened.");
    }

    public void CloseShopUI()
    {
        shopPanel.SetActive(false);
        Debug.Log("Shop closed.");
    }
}
