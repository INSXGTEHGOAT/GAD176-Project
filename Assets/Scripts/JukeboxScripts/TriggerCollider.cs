using JukeBox;
using System;
using TMPro;
using UnityEngine;

namespace JukeBox
{
    public class TriggerCollider : MonoBehaviour
    {
        [SerializeField] private UserInterface userInterface;
        [SerializeField] private GameObject CoinInput;
        [SerializeField] private Wallet wallet;
        [SerializeField] private int coinCost = 1;
        [SerializeField] private TMP_Text cointCostText;


        private void Start()
        {
            if (coinCost==1)
            {
                cointCostText.text = ("Press E to insert " + coinCost + " coin");
            }
            else
            {
                cointCostText.text = ("Press E to insert " + coinCost + " coins");
            }
            CoinInput.SetActive(false);
        }
        private void OnTriggerEnter(Collider other)
        {
            CoinInput.SetActive(true);
            if(Input.GetKey(KeyCode.E))
            {
                if (wallet.CanAfford(1))
                {
                    wallet.SpendMoney(1);
                }
            }
        }
        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                Debug.Log("Player exited the box");
                userInterface.CloseInterface();
                CoinInput.SetActive(false);
            }
        }
    }
}
/*if (other.CompareTag("Player"))
{
    Debug.Log("Player entered the box");
    userInterface.OpenInterFace();
}*/