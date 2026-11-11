using System;
using UnityEngine;

namespace Inheritance
{
    // Attach this to an empty GameObject called CameraEventsManager.
    // It shouts "the player was damaged" to anything that is listening.
    public class CameraEvents : MonoBehaviour
    {
        // Any script can subscribe to this event.
        // The float is the damage amount.
        public static event Action<float> OnPlayerDamaged;

        public void AnnounceDamage(float amount)
        {
            OnPlayerDamaged?.Invoke(amount);
        }
    }
}
