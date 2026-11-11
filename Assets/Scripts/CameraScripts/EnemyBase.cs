using UnityEngine;
using Inheritance;

namespace Inheritance
{
    // Attach to a Capsule GameObject. Tick "Is Trigger" on its Collider.
    public class EnemyBase : MonoBehaviour
    {
        // protected means: this class and its children can see it, but nothing else can.
        // SpikeEnemy will override this with a lower number.
        [SerializeField] protected float damage = 25f;

        void OnTriggerEnter(Collider other)
        {
            // Ask: does the thing we touched have a PlayerHealth script?
            if (other.GetComponent<PlayerHealth>() != null)
            {
                other.GetComponent<PlayerHealth>().TakeDamage(damage);
            }
        }
    }
}
