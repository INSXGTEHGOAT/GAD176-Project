using System;
using UnityEngine;

namespace Inheritance
{
   
    // This is the listener. It hears CameraEvents and tells ShakeEffect to play.
    // Attach to the CameraEffects GameObject.
    // Drag the ShakeEffect component into the Shake Effect slot.
    public class CameraEffectManager : MonoBehaviour
    {
        [SerializeField] private CameraEffect shakeEffect;
        [SerializeField] private ContinuousShakeEffect musicShakeEffect;              // jukebox
        [SerializeField] private MusicShakeProfile[] musicProfiles;

        void OnEnable()
        {
            // Subscribe — start listening for damage announcements.
            Debug.Log("CameraEffectManager subscribed");
            CameraEvents.OnPlayerDamaged += HandleDamage;
            CameraEvents.OnMusicStarted += HandleMusicStarted;
            CameraEvents.OnMusicStopped += HandleMusicStopped;
        }

        void OnDisable()
        {
            // Unsubscribe — stop listening when this object is off.
            CameraEvents.OnPlayerDamaged -= HandleDamage;
            CameraEvents.OnMusicStarted -= HandleMusicStarted;
            CameraEvents.OnMusicStopped -= HandleMusicStopped;
        }

        // Called automatically when OnPlayerDamaged fires.
        // A 25-damage hit gives 1.25 intensity. A 5-damage hit gives 0.25.
        void HandleDamage(float amount)
        {
            if (shakeEffect != null) {
                shakeEffect.Play(amount * 0.05f);
            }


    }
        void HandleMusicStarted(string genreName)
        {
            Debug.Log("Manager received genre: " + genreName);
            if (musicShakeEffect == null)
                return;

            foreach ( MusicShakeProfile p in musicProfiles)
            {
                if (p.genreName == genreName)
                {
                    musicShakeEffect.SetTarget(p.amplitude, p.frequency);
                    return;
                }
            }
            Debug.LogWarning("CameraEffectManager: No shake profile for genre " + genreName);
        }
        void HandleMusicStopped()
        {
            if (musicShakeEffect != null) musicShakeEffect.Stop();
        }

    }
}
