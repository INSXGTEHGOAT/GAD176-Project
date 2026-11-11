using UnityEngine;

namespace Inheritance
{
   
    // This is the listener. It hears CameraEvents and tells ShakeEffect to play.
    // Attach to the CameraEffects GameObject.
    // Drag the ShakeEffect component into the Shake Effect slot.
    public class CameraEffectManager : MonoBehaviour
    {
        [SerializeField] private CameraEffect shakeEffect;

        void OnEnable()
        {
            // Subscribe — start listening for damage announcements.
            CameraEvents.OnPlayerDamaged += HandleDamage;
        }

        void OnDisable()
        {
            // Unsubscribe — stop listening when this object is off.
            CameraEvents.OnPlayerDamaged -= HandleDamage;
        }

        // Called automatically when OnPlayerDamaged fires.
        // A 25-damage hit gives 1.25 intensity. A 5-damage hit gives 0.25.
        void HandleDamage(float amount)
        {
            if (shakeEffect != null) {
                Debug.Log("CameraEffectManager: Player took " + amount + " damage. Shaking camera.");
                shakeEffect.Play(amount * 0.05f);
        }
    }

    }
}
