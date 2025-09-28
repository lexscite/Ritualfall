using System;
using UnityEngine;

namespace Ritualfall
{
public class CollisionTriggerListener : MonoBehaviour
{
    public event Action<TokenView> Triggered;
    
    private void OnTriggerEnter(Collider other)
    {
        Triggered?.Invoke(null);
    }
}
}