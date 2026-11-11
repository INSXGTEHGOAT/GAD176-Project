using UnityEngine;
using Unity.Cinemachine;  

namespace Inheritance
{
    // Attach to the CameraEffects empty GameObject.
    // Drag your Cinemachine Camera's CinemachineImpulseSource component into the slot.
    public class ShakeEffect : CameraEffect
    {
        [SerializeField] private CinemachineImpulseSource impulseSource;

        // This is our version of the virtual Play method from CameraEffect.
        // It fires the Cinemachine impulse at the given intensity.
        public override void Play(float intensity)
        {
            if (impulseSource != null)
            {
                impulseSource.GenerateImpulse(intensity);
            }
            else
            {
                Debug.LogWarning("ShakeEffect: No impulse source assigned.");
            }
        }
    }
}
