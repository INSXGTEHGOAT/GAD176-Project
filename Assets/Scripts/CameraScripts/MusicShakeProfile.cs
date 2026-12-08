using UnityEngine;

namespace Inheritance
{
    [CreateAssetMenu(menuName = "Camera/Music Shake Profile")]
    public class MusicShakeProfile : ScriptableObject
    {
        public string genreName;                 // must match the jukebox's genreName
        public float amplitude = 1f;            // how strong
        public float frequency = 1f;           // how fast
    }
}
