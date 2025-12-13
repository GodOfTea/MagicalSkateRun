using System;
using UnityEngine;

namespace Gameplay.LevelComponents
{
    public class GroundSectionManager : MonoBehaviour
    {
        public event Action<Transform> OnGroundSpawn;
    
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent(out GroundCollisionHandler groundCollision))
            {
                OnGroundSpawn?.Invoke(groundCollision.groundPart.SpawnPoint);
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.TryGetComponent(out GroundCollisionHandler groundCollision))
            {
                groundCollision.groundPart.Deactivate();
            }
        }
    }
}
