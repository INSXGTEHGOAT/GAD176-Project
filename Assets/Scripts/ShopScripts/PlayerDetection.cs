using UnityEngine;
using UnityEngine.UI;

public class PlayerDetection : MonoBehaviour
{
    private bool isPlayerInTriggerZone = false;
    
    [SerializeField] private Image interactCue;

    private OpenShop openShop;

    private void Awake()
    {
        openShop = GetComponent<OpenShop>();
    }
    private void Update()
    {
        if (isPlayerInTriggerZone && Input.GetKeyDown(KeyCode.F))
        {
            InteractRequest();
        }
    }
    public void OnTriggerEnter(Collider other)
    {
        isPlayerInTriggerZone = true;

        if (other.CompareTag("Player"))
        {
            Debug.Log("The Player entered the zone!");

            if (interactCue != null)
            {
                interactCue.gameObject.SetActive(true);
                Debug.Log("Interact Cue activated.");   
            }
        }
    }
    

    public void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("The Player left the zone!");

            if (interactCue != null)
            {
                interactCue.gameObject.SetActive(false);
                Debug.Log("Interact Cue deactivated.");
            }
        }
    }

    private void InteractRequest()
    {
        Debug.Log("Player wants to interact with the shop.");
        openShop.OpenShopUI();
    }

}

