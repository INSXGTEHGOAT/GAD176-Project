using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Cashier : MonoBehaviour
{
    [Header("Cashier Prompt")]
    [SerializeField] private Image cashierPrompt;
    [SerializeField] private float displayDuration = 0.5f;

    [Header("Response Menu")]
    [SerializeField] private GameObject respondMenu;
    [SerializeField] private Button exchangeButton;
    [SerializeField] private Button shopPanelButton;

    private bool isPlayerInTriggerZone = false;
    private Coroutine hideCoroutine;

    [SerializeField] private OpenShop openShop;

    [SerializeField] private Exchange exchange;

    public void RespondMenuPanel() 
    {
        respondMenu.SetActive(true);
    }

    public void CloseRespondMenuPanel() 
    {
        respondMenu.SetActive(false);
    }

    private void Awake()
    {
        cashierPrompt.gameObject.SetActive(false);
        respondMenu.SetActive(false);
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInTriggerZone = true;

            Debug.Log("The Player entered the cashier zone.");

            CashierWelcomeMessage();
        }
    }


    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInTriggerZone = false;

            Debug.Log("The Player left the cashier zone.");

            if (hideCoroutine != null)
            {
                StopCoroutine(hideCoroutine);
                hideCoroutine = null;
            }

            cashierPrompt.gameObject.SetActive(false);
            respondMenu.SetActive(false);
        }
    }


    private void CashierWelcomeMessage()
    {
        cashierPrompt.gameObject.SetActive(true);
        respondMenu.SetActive(false);

        if (hideCoroutine != null)
        {
            StopCoroutine(hideCoroutine);
        }

        hideCoroutine = StartCoroutine(HidePromptAfterDelay());
    }


    private IEnumerator HidePromptAfterDelay()
    {
        yield return new WaitForSeconds(displayDuration);

        cashierPrompt.gameObject.SetActive(false);

        //only open the menu if the player is still there
        if (isPlayerInTriggerZone)
        {
            RespondMenuPanel();
        }

        hideCoroutine = null;
    }


    public void OpenShop()
    {
        if (!isPlayerInTriggerZone)
            return;

        Debug.Log("Player chose to open the shop.");
        openShop.OpenShopUI();
    }


    public void ExchangeMoney()
    {
        if (!isPlayerInTriggerZone)
            return;

        Debug.Log("Player chose to exchange money.");
        exchange.OpenExchangeUI();
    }
}



