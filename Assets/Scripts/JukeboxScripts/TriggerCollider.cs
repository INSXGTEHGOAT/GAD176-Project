using TMPro;
using UnityEngine;

namespace JukeBox
{
    public class TriggerCollider : MonoBehaviour
    {
        [SerializeField] private UserInterface userInterface;
        [SerializeField] private Coins Coins;
        [SerializeField] private int coinCost = 1;
        [SerializeField] private TMP_Text coinCostText;
 private bool playerInRange = false;

        private void Start()
        {
            if (coinCost == 1)
            {
                coinCostText.text = "Press E to insert " + coinCost + " coin";
            }
            else
            {
                coinCostText.text = "Press E to insert " + coinCost + " coins";
            }

            coinCostText.gameObject.SetActive(false);
        }

        private void Update()
        {
            if (playerInRange && Input.GetKeyDown(KeyCode.E))
            {
                Debug.Log("Player pressed E");

                if (Coins.SpendCoins(coinCost))
                {
                    Debug.Log("Coin inserted");
                    userInterface.OpenInterface();
                }
                else
                {
                    coinCostText.text = "Not enough credits to insert a coin";
                    Debug.Log("Not enough credits to insert a coin");
                }
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                if (coinCost == 1)
                {
                    coinCostText.text = "Press E to insert " + coinCost + " coin";
                }
                else
                {
                    coinCostText.text = "Press E to insert " + coinCost + " coins";
                }

                playerInRange = true;
                coinCostText.gameObject.SetActive(true);

                Debug.Log("Player entered the Jukebox box");
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                playerInRange = false;

                Debug.Log("Player exited the Jukebox box");

                userInterface.CloseInterface();
                coinCostText.gameObject.SetActive(false);
            }
        }
    }
}