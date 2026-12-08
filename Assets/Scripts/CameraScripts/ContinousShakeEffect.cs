using Inheritance;
using Unity.Cinemachine;
using UnityEngine;

namespace Inheritance
{
        public class ContinuousShakeEffect : CameraEffect
        {
            [SerializeField] private CinemachineBasicMultiChannelPerlin noise;  // the amount noise the camera would shake
            [SerializeField] private float easeSpeed = 2f;                      // smoother noise transition

            private float targetAmplitude;
            private float targetFrequency = 1f;

            public void SetTarget(float amplitude, float frequency)             //Camera effect manager calls this when the genre starts
            {
                targetAmplitude = amplitude;
                targetFrequency = frequency;
            }

        public override void Play(float intensity)
        {
            targetAmplitude = intensity;
        }
        public override void Stop()
        {
            targetAmplitude = 0f;
        }

            void Update()
            {
                if (noise == null) return;
                float t = easeSpeed * Time.deltaTime;
                noise.AmplitudeGain = Mathf.Lerp(noise.AmplitudeGain, targetAmplitude, t);     //through every frame the strength of the noise moves a bit closer to the targer level
                noise.FrequencyGain = Mathf.Lerp(noise.FrequencyGain, targetFrequency, t);     //through every frame the speed of the noise moves a bit closer to the targer level
        }
        }
    }
