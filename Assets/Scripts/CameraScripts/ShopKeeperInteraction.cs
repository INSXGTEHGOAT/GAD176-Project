using UnityEngine;
using UnityEngine.InputSystem;

namespace Inheritance
{
    public class ShopkeeperInteraction : MonoBehaviour
    {
        [SerializeField] private GameObject promptText;

        private bool playerIsNear = false;
        private bool isZoomed = false;

        void Start()
        {
            promptText.SetActive(false);
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                playerIsNear = true;
                promptText.SetActive(true);
                Debug.Log("Player is near");
            }
        }

        void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                playerIsNear = false;
                promptText.SetActive(false);

                if (isZoomed)
                {
                    isZoomed = false;
                    CameraEvents.AnnounceShopkeeperFocus(false);
                }
            }
        }

        void Update()
        {
            if (playerIsNear == false)
            {
                return;
            }

            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                Debug.Log("E pressed");

                if (isZoomed)
                {
                    isZoomed = false;
                }
                else
                {
                    isZoomed = true;
                }

                CameraEvents.AnnounceShopkeeperFocus(isZoomed);
                promptText.SetActive(!isZoomed);
            }
        }
    }
}
