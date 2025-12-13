using UnityEngine;

namespace Gameplay.LevelComponents
{
    public class GroundSpawner : MonoBehaviour
    {
        [SerializeField] private GroundSectionManager _groundSectionManager;
        [SerializeField] private Transform StartPoint;
        [SerializeField] private Transform Parent;
        [Header("Data")]
        [SerializeField] private GroundPart _groundPartPrefab;
        [SerializeField] private GroundPartWithPortal _groundPartWithPortalPrefab;
        
        private GroundPart _lastGroundPart;

        public void StartSpawn()
        {
            _groundSectionManager.OnGroundSpawn += SpawnGround;
        }

        public void StopSpawn()
        {
            _groundSectionManager.OnGroundSpawn -= SpawnGround;
        }
        
        public void SpawnGround(Transform spawnPoint)
        {
            Vector2 position = spawnPoint.position;
            GroundPart newGroundPart = Instantiate(_groundPartPrefab, Parent);
            newGroundPart.transform.position = position;
            _lastGroundPart = newGroundPart;
        }
        
        public GroundPartWithPortal SpawnPortal()
        {
            Vector2 position = _lastGroundPart.SpawnPoint.position;
            GroundPartWithPortal newGroundPart = Instantiate(_groundPartWithPortalPrefab, Parent);
            newGroundPart.transform.position = position;

            return newGroundPart;
        }

        public void Clear()
        {
            _lastGroundPart = null;
            var parts = Parent.GetComponentsInChildren<GroundPart>();
            for (var i = 0; i < parts.Length; i++)
                Destroy(parts[i].gameObject);
        }
    }
}