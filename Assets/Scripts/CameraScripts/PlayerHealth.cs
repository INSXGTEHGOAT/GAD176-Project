using UnityEngine;

namespace Inheritance
{
    // Holds the player's health and tells the camera system when the player is hurt.
    public class PlayerHealth : MonoBehaviour
    {
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private CameraEvents cameraEvents;   // drag CameraEventsManager here

        private float currentHealth;

        void start()
        {
            currentHealth = maxHealth;
        }

        // Enemies call this. Only this method changes health.
        public void TakeDamage(float amount)
        {
            currentHealth -= amount;
            Debug.Log("Player health: " + currentHealth);

            if (cameraEvents != null)
            {
                cameraEvents.AnnounceDamage(amount);
            }
            else
            {
                Debug.LogWarning("PlayerHealth: Camera Events slot is empty.");
            }
        }
    }
}
