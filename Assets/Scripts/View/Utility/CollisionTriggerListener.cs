using System;
using UnityEngine;

namespace Ritualfall
{
public class CollisionTriggerListener : MonoBehaviour
{
    public event Action<Collider> TriggerEnter;

    private void OnTriggerEnter(Collider other) { TriggerEnter?.Invoke(other); }
}
}