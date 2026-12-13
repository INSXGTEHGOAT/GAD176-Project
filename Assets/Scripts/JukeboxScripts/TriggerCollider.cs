using UnityEngine;

namespace JukeBox
{
    public class TriggerCollider : MonoBehaviour
    {
        [SerializeField] private UserInterface userInterface;
        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                Debug.Log("Player entered the box");
                userInterface.OpenInterFace();
            }
        }
        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                Debug.Log("Player exited the box");
                userInterface.CloseInterFace();
            }
        }
    }
}