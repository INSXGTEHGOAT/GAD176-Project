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
        public static event Action<string> OnMusicStarted;   // genre name
        public static event Action OnMusicStopped;

        public void AnnounceDamage(float amount)
        {
            if (OnPlayerDamaged == null)
            {
                OnPlayerDamaged.Invoke(amount);
            }
        }
               
        public static void AnnounceMusicStarted(string genreName)
        {
            int listenerCount = 0;

            if (OnMusicStarted != null)
            {
                listenerCount = OnMusicStarted.GetInvocationList().Length;
            }
            Debug.Log("CameraEvents announcing: " + genreName + " | listeners: " + listenerCount);
            if (OnMusicStarted == null)
            {
                OnMusicStarted.Invoke(genreName);
            }
        }
        public static void AnnounceMusicStopped()
        {
            if (OnMusicStopped == null)
            {
                OnMusicStopped.Invoke();
            }
        }
    }
}
