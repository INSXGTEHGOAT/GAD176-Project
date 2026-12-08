using UnityEngine;
using System.Collections;

namespace Inheritance
{
    // Child classes (like ShakeEffect) inherit from this and write their own Play.
    public class CameraEffect : MonoBehaviour
    {
        public virtual void Play(float intensity) { }
        public virtual void Stop() { }
    }
}