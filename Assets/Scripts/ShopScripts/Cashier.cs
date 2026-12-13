using Inheritance;
using System.Collections;
using UnityEngine;

public class Cashier : MonoBehaviour
{
    [Header("Cashier Prompt")]
    [SerializeField] private GameObject cashierPrompt;
    [SerializeField] private float displayDuration = 3f;

    [Header("Response Menu")]
    [SerializeField] private GameObject respondMenu;

    [Header("Panels")]
    [SerializeField] private OpenShop openShop;
    [SerializeField] private Exchange exchange;

    [SerializeField] private MonoBehaviour playerMovement;

    private bool isPlayerInTriggerZone = false;
    private bool interactionActive = false;
    private bool interactionEnded = false;

    private Coroutine promptCoroutine;


    private void Start()
    {
        cashierPrompt.SetActive(false);
        respondMenu.SetActive(false);
    }

    private void OnTriggerEnter(Collider other) //starts the cashier interaction when the player enters the trigger
    {
        if (!other.CompareTag("Player"))
            return;

        isPlayerInTriggerZone = true;

        if (interactionActive || interactionEnded)
            return;

        StartInteraction();
    }

    private void OnTriggerExit(Collider other) //ends and resets the interaction when the player leaves the trigger
    {
        if (!other.CompareTag("Player"))
            return;

        isPlayerInTriggerZone = false;

        EndInteraction();
        interactionEnded = false;
    }

    private void StartInteraction() //begins the interaction loop and temporarily disables player movement
    {
        interactionActive = true;

        respondMenu.SetActive(false);

        openShop.CloseShopUI();
        exchange.CloseExchangeUI();

        cashierPrompt.SetActive(true);

        if (promptCoroutine != null)
        {
            StopCoroutine(promptCoroutine);
        }

        promptCoroutine = StartCoroutine(ShowRespondMenuAfterPrompt());

        playerMovement.enabled = false;
    }

    private IEnumerator ShowRespondMenuAfterPrompt() //waits for the cashier prompt to finish before showing the response menu
    {
        yield return new WaitForSeconds(displayDuration);

        cashierPrompt.SetActive(false);

        if (interactionActive && isPlayerInTriggerZone)
        {
            respondMenu.SetActive(true);
        }

        promptCoroutine = null;
    }

    public void OpenShopPanel() //opens the shop from the cashier response menu
    {
        if (!interactionActive)
            return;

        respondMenu.SetActive(false);
        CameraEvents.AnnounceShopPanelToggled(false);

        exchange.CloseExchangeUI();
        CameraEvents.AnnounceShopPanelToggled(true);
        openShop.OpenShopUI();
    }

    
    public void OpenExchangePanel() //opens the currency exchange from the cashier response menu
    {
        if (!interactionActive)
            return;

        respondMenu.SetActive(false);

        openShop.CloseShopUI();
        exchange.OpenExchangeUI();
    }

    
    public void BackToRespondMenu() //returns from the shop or exchange panel to the cashier response menu
    {
        if (!interactionActive)
            return;

        openShop.CloseShopUI();
        exchange.CloseExchangeUI();

        respondMenu.SetActive(true);
    }

    public void LeaveInteraction() //leaves the cashier interaction and restores player movement
    {
        EndInteraction();
        interactionEnded = true;

        playerMovement.enabled = true;
    }


    private void EndInteraction() //closes all cashier UI and stops the active interaction
    {
        interactionActive = false;

        if (promptCoroutine != null)
        {
            StopCoroutine(promptCoroutine);
            promptCoroutine = null;
        }

        cashierPrompt.SetActive(false);
        respondMenu.SetActive(false);

        openShop.CloseShopUI();
        exchange.CloseExchangeUI();
    }
}