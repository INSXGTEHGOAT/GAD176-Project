using UnityEngine;

namespace JukeBox
{
    public class TriggerCollider : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                Debug.Log("Player entered the box");

                OpenInterFace();
            }
        }
    }
}