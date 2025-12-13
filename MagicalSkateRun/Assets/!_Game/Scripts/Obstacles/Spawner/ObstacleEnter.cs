using System;
using UnityEngine;

namespace __Game.Scripts.Obstacles
{
    public class ObstacleEnter : MonoBehaviour
    {
        public event Action Triggered;
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent(out Obstacle obstacle))
            {
                Triggered?.Invoke();
            }
        }
    }
}