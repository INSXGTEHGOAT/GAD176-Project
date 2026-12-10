using UnityEngine;

public class Exchange : MonoBehaviour
{
    [SerializeField] private GameObject exchangePanel; 
                                                                //opening and closing exchange panel

    private void Start()
    {
        exchangePanel.SetActive(false);
    }

    public void OpenExchangeUI()
    {
        exchangePanel.SetActive(true);
        Debug.Log("Exchange panel opened.");
    }

    public void CloseExchangeUI()
    {
        exchangePanel.SetActive(false);
        Debug.Log("Exchange panel closed.");
    }
}