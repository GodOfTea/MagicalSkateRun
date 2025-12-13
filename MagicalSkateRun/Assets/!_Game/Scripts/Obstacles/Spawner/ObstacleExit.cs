using System;
using UnityEngine;

namespace __Game.Scripts.Obstacles
{
    public class ObstacleExit : MonoBehaviour
    {
        public event Action<Obstacle> Triggered;
        
        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.TryGetComponent(out Obstacle obstacle))
            {
                Triggered?.Invoke(obstacle);
            }
        }
    }
}