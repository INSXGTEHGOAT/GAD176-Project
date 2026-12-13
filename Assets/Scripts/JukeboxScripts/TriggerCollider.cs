using JukeBox;
using UnityEngine;

namespace JukeBox
{
    public class TriggerCollider : MonoBehaviour
    {
        [SerializeField] private UserInterface userInterface;
        [SerializeField] private GameObject CoinInput;

        private void Start()
        {
            CoinInput.SetActive(false);
        }
        private void OnTriggerEnter(Collider other)
        {
            CoinInput.SetActive(true);
            if(Input.GetKey(KeyCode.Space))
            {
                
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