using UnityEngine;

namespace Gameplay.LevelComponents
{
    public class GroundPart : MonoBehaviour
    {
        public Transform SpawnPoint;
    
        public void Deactivate()
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
    }
}