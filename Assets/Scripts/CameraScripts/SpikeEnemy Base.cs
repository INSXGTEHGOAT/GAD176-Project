using UnityEngine;
using System.Collections;

namespace Inheritance
{

    // Derives from EnemyBase. Everything works the same except the damage is lower.
    // Attach to your spike asset. Tick "Is Trigger" on its Collider.
    public class SpikeEnemyBase : EnemyBase
    {
        void Start()
        {
            damage = 5f;   // Lower damage than the Capsule Enemy (25f).
            if (damage != 5f)
            {
                Debug.LogError("SpikeEnemyBase: Damage is not set to 5f!");
            }
        }

    
    }
}
